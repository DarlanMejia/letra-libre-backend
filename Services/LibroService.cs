using Microsoft.EntityFrameworkCore;
using LetraLibre.Constants;
using LetraLibre.Database;
using LetraLibre.Dtos.Common;
using LetraLibre.Dtos.Libros;
using LetraLibre.Entities;
using LetraLibre.Mappers;

namespace LetraLibre.Services
{
    public class LibroService : ILibroService
    {
        private readonly AppDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public LibroService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }

        public async Task<ResponseDto<PageDto<List<LibroDto>>>> ObtenerLibrosAsync(string searchTerm = "",
            int page = 1, int pageSize = 10)
        {
            page = Math.Abs(page);
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<LibroEntity> librosQuery = _context.Libros;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                librosQuery = librosQuery.Where(x => (x.Titulo + " " + x.Autor + " " + x.Categoria).Contains(searchTerm));
            }

            int totalRows = await librosQuery.CountAsync();

            var librosEntity = await librosQuery.OrderBy(x => x.Titulo).Skip(startIndex).Take(pageSize).ToListAsync();

            if (!librosEntity.Any())
            {
                return new ResponseDto<PageDto<List<LibroDto>>>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            var librosDto = LibroMapper.ListEntityToListDto(librosEntity);

            return new ResponseDto<PageDto<List<LibroDto>>>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Data = new PageDto<List<LibroDto>>
                {
                    CurrentPage = page == 0 ? 1 : page,
                    PageSize = pageSize,
                    TotalItems = totalRows,
                    TotalPages = (int)Math.Ceiling((double)totalRows / pageSize),
                    Items = librosDto,
                    HasNextPage = startIndex + pageSize < PAGE_SIZE_LIMIT &&
                        page < (int)Math.Ceiling((double)totalRows / pageSize),
                    HasPreviousPage = page > 1
                }
            };
        }

        public async Task<ResponseDto<LibroDto>> ObtenerLibroPorIdAsync(string id)
        {
            var libroEntity = await _context.Libros.FirstOrDefaultAsync(l => l.Id == id);
            if (libroEntity is null)
            {
                return new ResponseDto<LibroDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            return new ResponseDto<LibroDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Data = LibroMapper.EntityToDto(libroEntity)
            };
        }

        public async Task<ResponseDto<LibroActionResponseDto>> CrearLibroAsync(LibroCreateDto dto)
        {
            LibroEntity libroEntity = LibroMapper.CreateDtoToEntity(dto);
            _context.Libros.Add(libroEntity);
            await _context.SaveChangesAsync();
            return new ResponseDto<LibroActionResponseDto>
            {
                StatusCode = HttpStatusCode.CREATED,
                Status = true,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Data = new LibroActionResponseDto
                {
                    Id = libroEntity.Id
                }
            };
        }

        public async Task<ResponseDto<LibroActionResponseDto>> ActualizarLibroAsync(string id, LibroEditDto dto)
        {
            var libroExistente = await _context.Libros.FindAsync(id);

            if (libroExistente is null)
            {
                return new ResponseDto<LibroActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            var libroActualizando = LibroMapper.EntityDtoToEntity(libroExistente, dto);

            _context.Libros.Update(libroActualizando);
            await _context.SaveChangesAsync();

            return new ResponseDto<LibroActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = new LibroActionResponseDto
                {
                    Id = id
                }
            };
        }

        public async Task<ResponseDto<LibroActionResponseDto>> EliminarLibroAsync(string id)
        {
            var libroEntity = await _context.Libros.FirstOrDefaultAsync(p => p.Id == id);

            if (libroEntity is null)
            {
                return new ResponseDto<LibroActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Status = false,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND
                };
            }

            _context.Libros.Remove(libroEntity);
            await _context.SaveChangesAsync();

            return new ResponseDto<LibroActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Data = new LibroActionResponseDto
                {
                    Id = id
                }
            };
        }
    }
}