using RestobarApi.DTOs.Stock;

namespace RestobarApi.Services.Interfaces
{
    public interface IMovimientoStockService
    {
        Task ReabastecerAsync(int productoId, int usuarioId, ReabastecerDTO dto);
        Task AjustarStockAsync(int productoId, int usuarioId, AjustarStockDTO dto);
        Task RegistrarVentaAsync(int productoId, int cantidad, int pedidoId);
        Task<IEnumerable<MovimientoStockDTO>> ObtenerMovimientosAsync(int? productoId = null, int? limit = 50);
        Task<IEnumerable<MovimientoStockDTO>> ObtenerMovimientosPorFechaAsync(DateTime fecha);
    }
}
