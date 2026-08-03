using LetraLibre.Entities;
using Microsoft.EntityFrameworkCore;

namespace LetraLibre.Database
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider
        )
        {
            using IServiceScope scope =
                serviceProvider.CreateScope();

            AppDbContext context =
                scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            List<LibroEntity> librosIniciales =
                CrearLibrosIniciales();

            List<LibroEntity> librosExistentes =
                await context.Libros
                    .AsNoTracking()
                    .ToListAsync();

            HashSet<string> titulosExistentes = new(
                librosExistentes
                    .Where(libro =>
                        !string.IsNullOrWhiteSpace(libro.Titulo)
                    )
                    .Select(libro => libro.Titulo),
                StringComparer.OrdinalIgnoreCase
            );

            HashSet<string> imagenesExistentes = new(
                librosExistentes
                    .Where(libro =>
                        !string.IsNullOrWhiteSpace(libro.ImagenUrl)
                    )
                    .Select(libro => libro.ImagenUrl),
                StringComparer.OrdinalIgnoreCase
            );

            List<LibroEntity> librosFaltantes =
                librosIniciales
                    .Where(libro =>
                        !titulosExistentes.Contains(libro.Titulo) &&
                        !imagenesExistentes.Contains(libro.ImagenUrl)
                    )
                    .ToList();

            if (librosFaltantes.Count == 0)
            {
                return;
            }

            await context.Libros.AddRangeAsync(librosFaltantes);
            await context.SaveChangesAsync();
        }

        private static List<LibroEntity> CrearLibrosIniciales()
        {
            DateTime fechaActual = DateTime.UtcNow;

            return new List<LibroEntity>
            {
                CrearLibro(
                    "Como agua para chocolate",
                    "Laura Esquivel",
                    "Novela",
                    320m,
                    12,
                    new DateTime(1989, 1, 1),
                    "Una historia de familia, tradición, emociones y cocina.",
                    "/imagenes/libros/como-agua-para-chocolate.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "Cómo hacer que te pasen cosas buenas",
                    "Marian Rojas Estapé",
                    "Desarrollo personal",
                    390m,
                    10,
                    new DateTime(2018, 1, 1),
                    "Una guía para comprender las emociones y mejorar el bienestar.",
                    "/imagenes/libros/como-hacer-que-te-pasen-cosas-buenas.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "Crónica de una muerte anunciada",
                    "Gabriel García Márquez",
                    "Novela",
                    280m,
                    15,
                    new DateTime(1981, 1, 1),
                    "Una narración sobre un crimen anunciado y la responsabilidad colectiva.",
                    "/imagenes/libros/cronica-de-una-muerte-anunciada.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "Encuentra tu persona vitamina",
                    "Marian Rojas Estapé",
                    "Desarrollo personal",
                    410m,
                    9,
                    new DateTime(2021, 1, 1),
                    "Una reflexión sobre las relaciones y su influencia en el bienestar.",
                    "/imagenes/libros/encuentra-tu-persona-vitamina.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "Hábitos Atómicos",
                    "James Clear",
                    "Desarrollo personal",
                    450m,
                    10,
                    new DateTime(2018, 1, 1),
                    "Un método práctico para crear buenos hábitos y eliminar los malos.",
                    "/imagenes/libros/habitos-atomicos.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "La casa de los espíritus",
                    "Isabel Allende",
                    "Novela",
                    350m,
                    8,
                    new DateTime(1982, 1, 1),
                    "Una saga familiar marcada por la memoria, el amor y los cambios sociales.",
                    "/imagenes/libros/la-casa-de-los-espiritus.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "La chica del tren",
                    "Paula Hawkins",
                    "Suspenso",
                    330m,
                    11,
                    new DateTime(2015, 1, 1),
                    "Un misterio psicológico construido alrededor de recuerdos y secretos.",
                    "/imagenes/libros/la-chica-del-tren.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "La elegancia del erizo",
                    "Muriel Barbery",
                    "Novela",
                    300m,
                    7,
                    new DateTime(2006, 1, 1),
                    "Una historia sobre la inteligencia, la amistad y las apariencias.",
                    "/imagenes/libros/la-elegancia-del-erizo.jpg",
                    fechaActual
                ),
                CrearLibro(
                    "La verdad sobre el caso Harry Quebert",
                    "Joël Dicker",
                    "Misterio",
                    475m,
                    6,
                    new DateTime(2012, 1, 1),
                    "Una investigación literaria sobre un escritor, una desaparición y varios secretos.",
                    "/imagenes/libros/la-verdad-delcaso-sobre-harry.jpg",
                    fechaActual
                )
            };
        }

        private static LibroEntity CrearLibro(
            string titulo,
            string autor,
            string categoria,
            decimal precio,
            int stock,
            DateTime fechaPublicacion,
            string descripcion,
            string imagenUrl,
            DateTime fechaActual
        )
        {
            return new LibroEntity
            {
                Id = Guid.NewGuid().ToString(),
                Titulo = titulo,
                Autor = autor,
                ISBN = "No disponible",
                Editorial = "Edición de catálogo",
                Categoria = categoria,
                FechaPublicacion = fechaPublicacion,
                Precio = precio,
                Stock = stock,
                Descripcion = descripcion,
                ImagenUrl = imagenUrl,
                CreatedById = "seed",
                CreatedDate = fechaActual,
                UpdatedById = "seed",
                UpdatedDate = fechaActual
            };
        }
    }
}
