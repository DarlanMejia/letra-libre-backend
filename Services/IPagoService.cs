using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Pagos;

namespace LetraLibre.Services
{
    public interface IPagoService
    {
        Task<ResponseDto<SesionPagoDto>> CrearSesionPagoAsync(
            SolicitudPagoDto solicitud
        );

        Task<ResponseDto<ResultadoPagoDto>> ConfirmarPagoAsync(
            string sessionId
        );
    }
}