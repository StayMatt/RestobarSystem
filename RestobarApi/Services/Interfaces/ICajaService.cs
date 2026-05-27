using RestobarApi.DTOs.Caja;

namespace RestobarApi.Services.Interfaces
{
    public interface ICajaService
    {
        Task<ResumenCajaDTO> ObtenerResumenRangoAsync(DateTime desde, DateTime hasta);
        Task<IEnumerable<ProductoVendidoDTO>> ObtenerTopProductosRangoAsync(DateTime desde, DateTime hasta, int top = 10);
    }
}
