using LetraLibre.Dtos.Pedidos;
using LetraLibre.Services;
using Microsoft.AspNetCore.Mvc;

namespace LetraLibre.Controllers
{
    [Route("api/pedidos")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<ActionResult> CrearPedido(
            PedidoCreateDto dto)
        {
            var pedido =
                await _pedidoService.CrearPedidoAsync(dto);

            return StatusCode(
                pedido.StatusCode,
                pedido);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerPedidoPorId(
            string id)
        {
            var pedido =
                await _pedidoService.ObtenerPedidoPorIdAsync(id);

            return StatusCode(
                pedido.StatusCode,
                pedido);
        }

        [HttpGet]
        public async Task<ActionResult> ObtenerPedidos(
            int page = 1,
            int pageSize = 10)
        {
            var pedidos =
                await _pedidoService.ObtenerPedidosAsync(
                    page,
                    pageSize);

            return StatusCode(
                pedidos.StatusCode,
                pedidos);
        }
    }
}