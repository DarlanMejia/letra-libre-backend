using LetraLibre.Entities;
using Microsoft.EntityFrameworkCore;

namespace LetraLibre.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<LibroEntity> Libros { get; set; }
        public DbSet<PedidoEntity> Pedidos { get; set; }
        public DbSet<DetallePedidoEntity> DetallesPedido { get; set; }

    }
}