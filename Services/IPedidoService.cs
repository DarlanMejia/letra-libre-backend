using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Pedidos;

namespace LetraLibre.Services
{
    public interface IPedidoService
    {
        Task<ResponseDto<PedidoDto>> CrearPedidoAsync(
            PedidoCreateDto dto);

        Task<ResponseDto<PedidoDto>> ObtenerPedidoPorIdAsync(
            string id);

        Task<ResponseDto<PageDto<List<PedidoDto>>>> ObtenerPedidosAsync(
            int page = 1,
            int pageSize = 10);
    }
}