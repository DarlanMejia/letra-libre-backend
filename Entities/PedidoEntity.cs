using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetraLibre.Entities
{
    public class PedidoEntity : BaseEntity
    {
        [Required]
        [StringLength(120)]
        [Column("nombre_cliente")]
        public string NombreCliente { get; set; }

        [Required]
        [StringLength(120)]
        [Column("correo_cliente")]
        public string CorreoCliente { get; set; }

        //* Se guarda como texto en SQLite 
        [Column("estado_pago")]
        public string EstadoPago { get; set; }

        [Column("monto_total")]
        public decimal MontoTotal { get; set; }

        [Column("referencia_pago")]
        public string ReferenciaPago { get; set; }

        //* para que agregar autenticación después no requiera una migración adicional.
        [Column("usuario_id")]
        public string UsuarioId { get; set; }

        //* Se deja previsto para incluir envío nacional a futuro
        [Column("departamento_envio")]
        public string DepartamentoEnvio { get; set; }

        [Column("direccion_envio")]
        public string DireccionEnvio { get; set; }

        [Column("costo_envio")]
        public decimal CostoEnvio { get; set; }

        //* Un pedido tiene muchos detalles (líneas de compra).
        public List<DetallePedidoEntity> DetallesPedido { get; set; } = new List<DetallePedidoEntity>();
    }
}