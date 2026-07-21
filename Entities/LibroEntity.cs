using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LetraLibre.Entities
{
    public class LibroEntity : BaseEntity
    {
        [Required]
        [StringLength(120)]
        [Column("titulo")]
        public string Titulo { get; set; }

        [Required]
        [StringLength(80)]
        [Column("autor")]
        public string Autor { get; set; }

        [Column("isbn")]
        public string ISBN { get; set; }

        [Column("editorial")]
        public string Editorial { get; set; }

        [Column("categoria")]
        public string Categoria { get; set; }

        [Column("fecha_publicacion")]
        public DateTime FechaPublicacion { get; set; }

        [Column("precio")]
        public decimal Precio { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("descripcion")]
        public string Descripcion { get; set; }

        //* Imagen del libro para el catálogo 
        [Column("imagen_url")]
        public string ImagenUrl { get; set; }
    }
}