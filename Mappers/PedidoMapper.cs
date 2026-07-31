using LetraLibre.Dtos.Pedidos;
using LetraLibre.Entities;

namespace LetraLibre.Mappers
{
    public class PedidoMapper
    {
        public static PedidoEntity CreateDtoToEntity(
            PedidoCreateDto dto,
            List<DetallePedidoEntity> detallesPedido,
            decimal montoTotal)
        {
            var pedidoId = Guid.NewGuid().ToString();
            var fechaActual = DateTime.UtcNow;

            foreach (var detalle in detallesPedido)
            {
                detalle.PedidoId = pedidoId;
                detalle.CreatedDate = fechaActual;
                detalle.UpdatedDate = fechaActual;
            }

            return new PedidoEntity
            {
                Id = pedidoId,
                NombreCliente = dto.NombreCliente,
                CorreoCliente = dto.CorreoCliente,
                EstadoPago = "Pendiente",
                MontoTotal = montoTotal,
                ReferenciaPago = string.Empty,
                UsuarioId = dto.UsuarioId,
                DepartamentoEnvio = dto.DepartamentoEnvio,
                DireccionEnvio = dto.DireccionEnvio,
                CostoEnvio = dto.CostoEnvio,
                DetallesPedido = detallesPedido,
                CreatedDate = fechaActual,
                UpdatedDate = fechaActual
            };
        }

        public static DetallePedidoEntity DetalleDtoToEntity(
            DetallePedidoDto dto,
            LibroEntity libro)
        {
            return new DetallePedidoEntity
            {
                Id = Guid.NewGuid().ToString(),
                LibroId = libro.Id,
                Cantidad = dto.Cantidad,
                PrecioUnitario = libro.Precio
            };
        }

        public static PedidoDto EntityToDto(PedidoEntity entity)
        {
            return new PedidoDto
            {
                Id = entity.Id,
                NombreCliente = entity.NombreCliente,
                CorreoCliente = entity.CorreoCliente,
                EstadoPago = entity.EstadoPago,
                MontoTotal = entity.MontoTotal,
                ReferenciaPago = entity.ReferenciaPago,
                UsuarioId = entity.UsuarioId,
                DepartamentoEnvio = entity.DepartamentoEnvio,
                DireccionEnvio = entity.DireccionEnvio,
                CostoEnvio = entity.CostoEnvio,

                DetallesPedido = entity.DetallesPedido
                    .Select(detalle => new DetallePedidoDto
                    {
                        LibroId = detalle.LibroId,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario
                    })
                    .ToList()
            };
        }

        public static List<PedidoDto> ListEntityToListDto(
            List<PedidoEntity> entities)
        {
            return entities
                .Select(EntityToDto)
                .ToList();
        }
    }
}