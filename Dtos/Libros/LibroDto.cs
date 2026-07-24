namespace LetraLibre.Dtos.Libros
{
    public class LibroDto
    {
        public string Id { get; set; }
        public string Titulo { get; set; }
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