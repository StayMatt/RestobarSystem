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
        public DbSet<MovimientoStock> MovimientosStock { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // 1. SEMBRAR ROLES (Los cimientos del sistema)
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Cajera" },
                new Rol { Id = 3, Nombre = "Mesera" },
                new Rol { Id = 4, Nombre = "Cocinero" },
                new Rol { Id = 5, Nombre = "Bartender" }
            );

            // 2. SEMBRAR USUARIO ADMINISTRADOR INICIAL
            // Importante: Como aún no tenemos encriptación, la contraseña va en texto plano.
            // En un proyecto real aquí se pondría el hash de la contraseña.
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "admin123", // Esta será tu contraseña inicial
                    NombreCompleto = "Administrador del Sistema",
                    RolId = 1 // Vinculado al Rol de Administrador
                }
            );

            modelBuilder.Entity<Producto>().Property(p => p.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>().Property(p => p.Costo).HasPrecision(10, 2); // <-- NUEVA LÍNEA
            modelBuilder.Entity<Pedido>().Property(p => p.TotalAcumulado).HasPrecision(10, 2);
            modelBuilder.Entity<DetallePedido>().Property(d => d.PrecioUnit).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>()
        .ToTable(t => t.HasCheckConstraint("CK_Stock_NoNegativo", "[StockActual] >= 0"));
        }
    }
}