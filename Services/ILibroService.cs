using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Libros;

namespace LetraLibre.Services
{
    public class ILibroService
    {
        Task<ResponseDto<PageDto<List<LibroDto>>>> ObtenerLibrosAsync(string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<LibroDto>> ObtenerLibroPorIdAsync(string id);
        Task<ResponseDto<LibroActionResponseDto>> CrearLibroAsync(LibroCreateDto dto);
        Task<ResponseDto<LibroActionResponseDto>> ActualizarLibroAsync(string id, LibroEditDto dto);
        Task<ResponseDto<LibroActionResponseDto>> EliminarLibroAsync(string id);
           
    }
}