using LetraLibre.Dtos.Libros;
using LetraLibre.Entities;

namespace LetraLibre.Mappers
{
    public class LibroMapper
    {
        public static LibroEntity CreateDtoToEntity(LibroCreateDto dto)
        {
            return new LibroEntity
            {
                Id = Guid.NewGuid().ToString(),
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                ISBN = dto.ISBN,
                Editorial = dto.Editorial,
                Categoria = dto.Categoria,
                FechaPublicacion = dto.FechaPublicacion,
                Precio = dto.Precio,
                Stock = dto.Stock,
                Descripcion = dto.Descripcion,
                ImagenUrl = dto.ImagenUrl,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };
        }

        public static LibroDto EntityToDto(LibroEntity entity)
        {
            return new LibroDto
            {
                Id = entity.Id,
                Titulo = entity.Titulo,
                Autor = entity.Autor,
                ISBN = entity.ISBN,
                Editorial = entity.Editorial,
                Categoria = entity.Categoria,
                FechaPublicacion = entity.FechaPublicacion,
                Precio = entity.Precio,
                Stock = entity.Stock,
                Descripcion = entity.Descripcion,
                ImagenUrl = entity.ImagenUrl
            };
        }

        public static LibroEntity EntityDtoToEntity(LibroEntity entity, LibroEditDto dto)
        {
            entity.Titulo = dto.Titulo;
            entity.Autor = dto.Autor;
            entity.ISBN = dto.ISBN;
            entity.Editorial = dto.Editorial;
            entity.Categoria = dto.Categoria;
            entity.FechaPublicacion = dto.FechaPublicacion;
            entity.Precio = dto.Precio;
            entity.Stock = dto.Stock;
            entity.Descripcion = dto.Descripcion;
            entity.ImagenUrl = dto.ImagenUrl;
            entity.UpdatedDate = DateTime.UtcNow;
            return entity;
        }

        public static List<LibroDto> ListEntityToListDto(List<LibroEntity> entities)
        {
            return entities.Select(libro => new LibroDto
            {
                Id = libro.Id,
                Titulo = libro.Titulo,
                Autor = libro.Autor,
                ISBN = libro.ISBN,
                Editorial = libro.Editorial,
                Categoria = libro.Categoria,
                FechaPublicacion = libro.FechaPublicacion,
                Precio = libro.Precio,
                Stock = libro.Stock,
                Descripcion = libro.Descripcion,
                ImagenUrl = libro.ImagenUrl
            }).ToList();
        }
    }
}