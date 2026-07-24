using System.ComponentModel.DataAnnotations;

namespace LetraLibre.Dtos.Libros
{
    public class LibroCreateDto
    {
        [Display(Name = "Título")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        [StringLength(120, ErrorMessage = "El {0} debe tener un mínimo de {2} y un máximo de {1} caracteres.", MinimumLength = 2)]
        public string Titulo { get; set; }

        [Display(Name = "Autor")]
        [Required(ErrorMessage = "El {0} es requerido.")]
        [StringLength(80, ErrorMessage = "El {0} debe tener un mínimo de {2} y un máximo de {1} caracteres.", MinimumLength = 3)]
        public string Autor { get; set; }

        public string ISBN { get; set; }
        public string Editorial { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Descripcion { get; set; }
        public string ImagenUrl { get; set; }
    }
}