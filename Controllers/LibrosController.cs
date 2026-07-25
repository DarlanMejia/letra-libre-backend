using LetraLibre.Dtos.Libros;
using LetraLibre.Services;
using Microsoft.AspNetCore.Mvc;

namespace LetraLibre.Controllers
{
    [Route("api/libros")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;
        
        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpGet]
        public async Task<ActionResult> ObtenerLibros(string searchTerm = "", int page = 1, int pageSize = 10)
        {
            var libros = await _libroService.ObtenerLibrosAsync(searchTerm, page, pageSize);
            return StatusCode(libros.StatusCode, libros); 
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerLibros(string id)
        {
            var libro = await _libroService.ObtenerLibroPorIdAsync(id);
            return StatusCode(libro.StatusCode, libro);
        }

        [HttpPost]
        public async Task<ActionResult> CrearLibro(LibroCreateDto dto)
        {
            var libro = await _libroService.CrearLibroAsync(dto);
            return StatusCode(libro.StatusCode, libro);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarLibro(string id, LibroEditDto dto)
        {
            var actualizado = await _libroService.ActualizarLibroAsync(id, dto);
            return StatusCode(actualizado.StatusCode, actualizado);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarLibro(string id)
        {
            var eliminado = await _libroService.EliminarLibroAsync(id);
            return StatusCode(eliminado.StatusCode, eliminado);
        }

    }
}