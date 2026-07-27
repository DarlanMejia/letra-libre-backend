namespace LetraLibre.Dtos.Pagos
{
    public class ResultadoPagoDto
    {
        public string PedidoId { get; set; }

        public string SessionId { get; set; }

        public string EstadoPago { get; set; }

        public bool PagoCompletado { get; set; }

        public decimal MontoPagado { get; set; }

        public string Moneda { get; set; }

        public string ReferenciaPago { get; set; }

        public DateTime? FechaPago { get; set; }
    }
}