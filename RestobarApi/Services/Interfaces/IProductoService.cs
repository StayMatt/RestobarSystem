using RestobarApi.DTOs.Producto;

namespace RestobarApi.Services.Interfaces
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoDTO>> ObtenerTodosAsync();
        Task<IEnumerable<ProductoDTO>> ObtenerActivosAsync();
        Task<IEnumerable<ProductoDTO>> ObtenerAlertasStockAsync();
        Task<ProductoDTO> CrearAsync(CrearProductoDTO dto);
        Task<ProductoDTO> ActualizarAsync(int id, CrearProductoDTO dto);
        Task ActualizarStockAsync(int id, int cantidadNueva);
        Task CambiarDisponibilidadAsync(int id, bool activo);
        Task CambiarPrecioAsync(int id, decimal nuevoPrecio);
        Task EliminarAsync(int id);
    }
}