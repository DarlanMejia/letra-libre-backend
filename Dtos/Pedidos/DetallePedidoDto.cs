namespace LetraLibre.Dtos.Pedidos
{
    public class DetallePedidoDto
    {
        public string LibroId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }
}