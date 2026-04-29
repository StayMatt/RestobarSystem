using Microsoft.EntityFrameworkCore;
using RestobarApi.Models;

namespace RestobarApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>().Property(p => p.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<Pedido>().Property(p => p.TotalAcumulado).HasPrecision(10, 2);
            modelBuilder.Entity<DetallePedido>().Property(d => d.PrecioUnit).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>()
        .ToTable(t => t.HasCheckConstraint("CK_Stock_NoNegativo", "[StockActual] >= 0"));
        }
    }
}