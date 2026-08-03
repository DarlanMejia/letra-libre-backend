using LetraLibre.Constants;
using LetraLibre.Database;
using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Pagos;
using LetraLibre.Entities;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace LetraLibre.Services
{
    public class PagoServiceStripe : IPagoService
    {
        private const string MONEDA = "hnl";
        private const int MINUTOS_EXPIRACION = 30;

        private readonly AppDbContext _context;
        private readonly SessionService _sessionService;

        public PagoServiceStripe(
            AppDbContext context,
            IConfiguration configuration
        )
        {
            _context = context;

            string claveSecreta = configuration["Stripe:SecretKey"];

            if (string.IsNullOrWhiteSpace(claveSecreta))
            {
                throw new InvalidOperationException(
                    "No se encontró la clave Stripe:SecretKey."
                );
            }

            StripeClient stripeClient = new StripeClient(claveSecreta);
            _sessionService = new SessionService(stripeClient);
        }

        public async Task<ResponseDto<SesionPagoDto>> CrearSesionPagoAsync(
            SolicitudPagoDto solicitud
        )
        {
            try
            {
                PedidoEntity pedido = await _context.Pedidos
                    .FirstOrDefaultAsync(p => p.Id == solicitud.PedidoId);

                if (pedido is null)
                {
                    return new ResponseDto<SesionPagoDto>
                    {
                        StatusCode = HttpStatusCode.NOT_FOUND,
                        Status = false,
                        Message = HttpMessageResponse.REGISTER_NOT_FOUND
                    };
                }

                if (pedido.EstadoPago == EstadoPagoConstants.PAGADO)
                {
                    return new ResponseDto<SesionPagoDto>
                    {
                        StatusCode = HttpStatusCode.CONFLICT,
                        Status = false,
                        Message = "El pedido ya se encuentra pagado."
                    };
                }

                if (pedido.MontoTotal <= 0)
                {
                    return new ResponseDto<SesionPagoDto>
                    {
                        StatusCode = HttpStatusCode.BAD_REQUEST,
                        Status = false,
                        Message = "El monto total del pedido debe ser mayor que cero."
                    };
                }

                long montoEnCentavos = decimal.ToInt64(
                    decimal.Round(
                        pedido.MontoTotal * 100m,
                        0,
                        MidpointRounding.AwayFromZero
                    )
                );

                DateTime fechaExpiracion =
                    DateTime.UtcNow.AddMinutes(MINUTOS_EXPIRACION);

                SessionCreateOptions opciones = new SessionCreateOptions
                {
                    Mode = "payment",

                    PaymentMethodTypes = new List<string>
                    {
                        "card"
                    },

                    ClientReferenceId = pedido.Id,

                    SuccessUrl = AgregarSessionIdAUrl(
                        solicitud.UrlExito
                    ),

                    CancelUrl = solicitud.UrlCancelacion,

                    ExpiresAt = fechaExpiracion,

                    Metadata = new Dictionary<string, string>
                    {
                        { "pedido_id", pedido.Id }
                    },

                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            Quantity = 1,

                            PriceData =
                                new SessionLineItemPriceDataOptions
                                {
                                    Currency = MONEDA,
                                    UnitAmount = montoEnCentavos,

                                    ProductData =
                                        new SessionLineItemPriceDataProductDataOptions
                                        {
                                            Name = $"Pedido {pedido.Id}",
                                            Description =
                                                "Compra realizada en Letra Libre"
                                        }
                                }
                        }
                    }
                };

                Session sesion =
                    await _sessionService.CreateAsync(opciones);

                pedido.EstadoPago = EstadoPagoConstants.PENDIENTE;
                pedido.ReferenciaPago = sesion.Id;
                pedido.UpdatedDate = DateTime.UtcNow;

                _context.Pedidos.Update(pedido);
                await _context.SaveChangesAsync();

                return new ResponseDto<SesionPagoDto>
                {
                    StatusCode = HttpStatusCode.CREATED,
                    Status = true,
                    Message = "Sesión de pago creada correctamente.",

                    Data = new SesionPagoDto
                    {
                        PedidoId = pedido.Id,
                        SessionId = sesion.Id,
                        UrlPago = sesion.Url,
                        EstadoPago = pedido.EstadoPago,
                        FechaExpiracion = sesion.ExpiresAt
                    }
                };
            }
            catch (TaskCanceledException)
            {
                return new ResponseDto<SesionPagoDto>
                {
                    StatusCode = HttpStatusCode.SERVICE_UNAVAILABLE,
                    Status = false,
                    Message =
                        "Se agotó el tiempo de espera al comunicarse con Stripe."
                };
            }
            catch (StripeException ex)
            {
                return new ResponseDto<SesionPagoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message =
                        $"Stripe no pudo crear la sesión de pago: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<SesionPagoDto>
                {
                    StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR,
                    Status = false,
                    Message =
                        $"Ocurrió un error al crear la sesión de pago: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto<ResultadoPagoDto>> ConfirmarPagoAsync(
            string sessionId
        )
        {
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return new ResponseDto<ResultadoPagoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message =
                        "El identificador de la sesión es obligatorio."
                };
            }

            try
            {
                SessionGetOptions opciones =
                    new SessionGetOptions
                    {
                        Expand = new List<string>
                        {
                            "payment_intent"
                        }
                    };

                Session sesion =
                    await _sessionService.GetAsync(
                        sessionId,
                        opciones
                    );

                PedidoEntity pedido = await _context.Pedidos
                    .FirstOrDefaultAsync(
                        p =>
                            p.ReferenciaPago == sessionId ||
                            p.Id == sesion.ClientReferenceId
                    );

                if (pedido is null)
                {
                    return new ResponseDto<ResultadoPagoDto>
                    {
                        StatusCode = HttpStatusCode.NOT_FOUND,
                        Status = false,
                        Message = HttpMessageResponse.REGISTER_NOT_FOUND
                    };
                }

                bool pagoCompletado =
                    sesion.PaymentStatus == "paid";

                bool pagoRechazado =
                    sesion.PaymentIntent?.LastPaymentError is not null ||
                    (
                        sesion.Status == "complete" &&
                        sesion.PaymentStatus == "unpaid"
                    );

                string estadoPago;
                string mensaje;

                if (pagoCompletado)
                {
                    estadoPago = EstadoPagoConstants.PAGADO;
                    mensaje = "El pago fue confirmado correctamente.";
                }
                else if (sesion.Status == "expired")
                {
                    estadoPago = EstadoPagoConstants.CANCELADO;
                    mensaje =
                        "La sesión de pago expiró por tiempo de espera.";
                }
                else if (pagoRechazado)
                {
                    estadoPago = EstadoPagoConstants.FALLIDO;
                    mensaje =
                        "El pago fue rechazado o no pudo completarse.";
                }
                else
                {
                    estadoPago = EstadoPagoConstants.PENDIENTE;
                    mensaje = "El pago todavía está pendiente.";
                }

                pedido.EstadoPago = estadoPago;
                pedido.ReferenciaPago = sesion.Id;
                pedido.UpdatedDate = DateTime.UtcNow;

                _context.Pedidos.Update(pedido);
                await _context.SaveChangesAsync();

                long montoRecibido =
                    sesion.PaymentIntent?.AmountReceived ??
                    (
                        pagoCompletado
                            ? sesion.AmountTotal ?? 0
                            : 0
                    );

                return new ResponseDto<ResultadoPagoDto>
                {
                    StatusCode = HttpStatusCode.OK,
                    Status = true,
                    Message = mensaje,

                    Data = new ResultadoPagoDto
                    {
                        PedidoId = pedido.Id,
                        SessionId = sesion.Id,
                        EstadoPago = estadoPago,
                        PagoCompletado = pagoCompletado,
                        MontoPagado = montoRecibido / 100m,
                        Moneda = sesion.Currency ?? MONEDA,
                        ReferenciaPago = sesion.Id,
                        FechaPago = pagoCompletado
                            ? DateTime.UtcNow
                            : null
                    }
                };
            }
            catch (TaskCanceledException)
            {
                return new ResponseDto<ResultadoPagoDto>
                {
                    StatusCode = HttpStatusCode.SERVICE_UNAVAILABLE,
                    Status = false,
                    Message =
                        "Se agotó el tiempo de espera al comunicarse con Stripe."
                };
            }
            catch (StripeException ex)
            {
                return new ResponseDto<ResultadoPagoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message =
                        $"Stripe no pudo consultar la sesión: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<ResultadoPagoDto>
                {
                    StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR,
                    Status = false,
                    Message =
                        $"Ocurrió un error al confirmar el pago: {ex.Message}"
                };
            }
        }

        private static string AgregarSessionIdAUrl(string url)
        {
            string separador = url.Contains("?") ? "&" : "?";

            return
                $"{url}{separador}session_id={{CHECKOUT_SESSION_ID}}";
        }
    }
}