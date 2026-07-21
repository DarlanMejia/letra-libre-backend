using System.ComponentModel.DataAnnotations.Schema;

namespace LetraLibre.Entities
{
    public class DetallePedidoEntity : BaseEntity   
    {
        [Column("pedido_id")]
        public string PedidoId { get; set; }
        public PedidoEntity Pedido { get; set; }

        [Column("libro_id")]
        public string LibroId { get; set; }
        public LibroEntity Libro { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        //* Se guarda el precio al momento de la compra (no el precio actual del libro),
        //* así si el precio del libro cambia después, el historial del pedido no se altera.
        [Column("precio_unitario")]
        public decimal PrecioUnitario { get; set; }
    }
}