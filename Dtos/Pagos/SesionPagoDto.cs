namespace LetraLibre.Dtos.Pagos
{
    public class SesionPagoDto
    {
        public string PedidoId { get; set; }

        public string SessionId { get; set; }

        public string UrlPago { get; set; }

        public string EstadoPago { get; set; }

        public DateTime FechaExpiracion { get; set; }
    }
}