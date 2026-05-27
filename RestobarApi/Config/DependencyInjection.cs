using RestobarApi.Services.Implementations;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            // Servicios de negocio
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IMesaService, MesaService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<IPedidoService, PedidoService>();

            // --- ESTAS DOS SON CRÍTICAS PARA EL LOGIN ---
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IAuthService, AuthService>();

            // Caja y Stock
            services.AddScoped<IMovimientoStockService, MovimientoStockService>();
            services.AddScoped<ICajaService, CajaService>();

            return services;
        }
    }
}