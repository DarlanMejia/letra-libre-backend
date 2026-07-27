namespace LetraLibre.Dtos.Pedidos
{
    public class PedidoCreateDto
    {
        public string NombreCliente { get; set; }

        public string CorreoCliente { get; set; }

        public string UsuarioId { get; set; }

        public string DepartamentoEnvio { get; set; }

        public string DireccionEnvio { get; set; }

        public decimal CostoEnvio { get; set; }

        public List<DetallePedidoDto> DetallesPedido { get; set; }
            = new List<DetallePedidoDto>();
    }
}