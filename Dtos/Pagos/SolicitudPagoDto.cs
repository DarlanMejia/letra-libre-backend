using System.ComponentModel.DataAnnotations;

namespace LetraLibre.Dtos.Pagos
{
    public class SolicitudPagoDto
    {
        [Required(ErrorMessage = "El identificador del pedido es obligatorio.")]
        public string PedidoId { get; set; }

        [Required(ErrorMessage = "La URL de éxito es obligatoria.")]
        [Url(ErrorMessage = "La URL de éxito no tiene un formato válido.")]
        public string UrlExito { get; set; }

        [Required(ErrorMessage = "La URL de cancelación es obligatoria.")]
        [Url(ErrorMessage = "La URL de cancelación no tiene un formato válido.")]
        public string UrlCancelacion { get; set; }
    }
}