using LetraLibre.Constants;
using LetraLibre.Database;
using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Pedidos;
using LetraLibre.Entities;
using LetraLibre.Mappers;
using Microsoft.EntityFrameworkCore;

namespace LetraLibre.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly AppDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public PedidoService(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;

            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");

            if (PAGE_SIZE <= 0)
            {
                PAGE_SIZE = 10;
            }

            if (PAGE_SIZE_LIMIT <= 0)
            {
                PAGE_SIZE_LIMIT = 100;
            }
        }

        public async Task<ResponseDto<PedidoDto>> CrearPedidoAsync(
            PedidoCreateDto dto)
        {
            if (dto is null)
            {
                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = "Los datos del pedido son obligatorios."
                };
            }

            if (dto.DetallesPedido is null || !dto.DetallesPedido.Any())
            {
                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = "El pedido debe contener al menos un libro."
                };
            }

            if (dto.CostoEnvio < 0)
            {
                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = "El costo de envío no puede ser negativo."
                };
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var detallesPedido = new List<DetallePedidoEntity>();
                decimal subtotalLibros = 0;

                var detallesAgrupados = dto.DetallesPedido
                    .GroupBy(detalle => detalle.LibroId)
                    .Select(grupo => new DetallePedidoDto
                    {
                        LibroId = grupo.Key,
                        Cantidad = grupo.Sum(detalle => detalle.Cantidad)
                    })
                    .ToList();

                foreach (var detalleDto in detallesAgrupados)
                {
                    if (string.IsNullOrWhiteSpace(detalleDto.LibroId))
                    {
                        await transaction.RollbackAsync();

                        return new ResponseDto<PedidoDto>
                        {
                            StatusCode = HttpStatusCode.BAD_REQUEST,
                            Status = false,
                            Message = "Todos los detalles deben incluir un libro."
                        };
                    }

                    if (detalleDto.Cantidad <= 0)
                    {
                        await transaction.RollbackAsync();

                        return new ResponseDto<PedidoDto>
                        {
                            StatusCode = HttpStatusCode.BAD_REQUEST,
                            Status = false,
                            Message = "La cantidad de cada libro debe ser mayor que cero."
                        };
                    }

                    var libroEntity = await _context.Libros
                        .FirstOrDefaultAsync(
                            libro => libro.Id == detalleDto.LibroId);

                    if (libroEntity is null)
                    {
                        await transaction.RollbackAsync();

                        return new ResponseDto<PedidoDto>
                        {
                            StatusCode = HttpStatusCode.NOT_FOUND,
                            Status = false,
                            Message =
                                $"No se encontró el libro con Id {detalleDto.LibroId}."
                        };
                    }

                    if (libroEntity.Stock < detalleDto.Cantidad)
                    {
                        await transaction.RollbackAsync();

                        return new ResponseDto<PedidoDto>
                        {
                            StatusCode = HttpStatusCode.CONFLICT,
                            Status = false,
                            Message =
                                $"Stock insuficiente para el libro '{libroEntity.Titulo}'. " +
                                $"Disponible: {libroEntity.Stock}."
                        };
                    }

                    var detalleEntity =
                        PedidoMapper.DetalleDtoToEntity(
                            detalleDto,
                            libroEntity);

                    detallesPedido.Add(detalleEntity);

                    subtotalLibros +=
                        libroEntity.Precio * detalleDto.Cantidad;

                    libroEntity.Stock -= detalleDto.Cantidad;
                }

                decimal montoTotal =
                    subtotalLibros + dto.CostoEnvio;

                var pedidoEntity =
                    PedidoMapper.CreateDtoToEntity(
                        dto,
                        detallesPedido,
                        montoTotal);

                _context.Pedidos.Add(pedidoEntity);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.CREATED,
                    Status = true,
                    Message = HttpMessageResponse.REGISTER_CREATED,
                    Data = PedidoMapper.EntityToDto(pedidoEntity)
                };
            }
            catch
            {
                await transaction.RollbackAsync();

                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.INTERNAL_SERVER_ERROR,
                    Status = false,
                    Message = "Ocurrió un error al crear el pedido."
                };
            }
        }

        public async Task<ResponseDto<PedidoDto>>
            ObtenerPedidoPorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.BAD_REQUEST,
                    Status = false,
                    Message = "El Id del pedido es obligatorio."
                };
            }

            var pedidoEntity = await _context.Pedidos
                .AsNoTracking()
                .Include(pedido => pedido.DetallesPedido)
                .FirstOrDefaultAsync(pedido => pedido.Id == id);

            if (pedidoEntity is null)
            {
                return new ResponseDto<PedidoDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            return new ResponseDto<PedidoDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Data = PedidoMapper.EntityToDto(pedidoEntity)
            };
        }

        public async Task<ResponseDto<PageDto<List<PedidoDto>>>>
            ObtenerPedidosAsync(
                int page = 1,
                int pageSize = 10)
        {
            if (page <= 0)
            {
                page = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = PAGE_SIZE;
            }

            if (pageSize > PAGE_SIZE_LIMIT)
            {
                pageSize = PAGE_SIZE_LIMIT;
            }

            int startIndex = (page - 1) * pageSize;

            IQueryable<PedidoEntity> pedidosQuery =
                _context.Pedidos
                    .AsNoTracking()
                    .Include(pedido => pedido.DetallesPedido);

            int totalItems = await pedidosQuery.CountAsync();

            var pedidosEntity = await pedidosQuery
                .OrderByDescending(pedido => pedido.CreatedDate)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            if (!pedidosEntity.Any())
            {
                return new ResponseDto<PageDto<List<PedidoDto>>>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            int totalPages =
                (int)Math.Ceiling((double)totalItems / pageSize);

            var pedidosDto =
                PedidoMapper.ListEntityToListDto(pedidosEntity);

            return new ResponseDto<PageDto<List<PedidoDto>>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = new PageDto<List<PedidoDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = totalPages,
                    Items = pedidosDto,
                    HasNextPage = page < totalPages,
                    HasPreviousPage = page > 1
                }
            };
        }
    }
}