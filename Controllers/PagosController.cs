using LetraLibre.Dtos.Pagos;
using LetraLibre.Services;
using Microsoft.AspNetCore.Mvc;

namespace LetraLibre.Controllers
{
    [Route("api/pagos")]
    [ApiController]
    public class PagosController : ControllerBase
    {
        private readonly IPagoService _pagoService;

        public PagosController(IPagoService pagoService)
        {
            _pagoService = pagoService;
        }

        [HttpPost("crear-sesion")]
        public async Task<ActionResult> CrearSesionPago(
            SolicitudPagoDto solicitud
        )
        {
            var resultado =
                await _pagoService.CrearSesionPagoAsync(solicitud);

            return StatusCode(resultado.StatusCode, resultado);
        }

        [HttpGet("confirmar/{sessionId}")]
        public async Task<ActionResult> ConfirmarPago(
            string sessionId
        )
        {
            var resultado =
                await _pagoService.ConfirmarPagoAsync(sessionId);

            return StatusCode(resultado.StatusCode, resultado);
        }
    }
}