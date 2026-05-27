using RestobarApi.DTOs.Mesa;

namespace RestobarApi.Services.Interfaces
{
    public interface IMesaService
    {
        Task<IEnumerable<MesaDTO>> ObtenerTodasAsync();
        Task<MesaDTO> ObtenerPorIdAsync(int id);
        Task<MesaDTO> CrearAsync(CrearMesaDTO dto);
        Task CambiarEstadoAsync(int id, string nuevoEstado);
        Task CambiarNumeroAsync(int id, int nuevoNumero);
        Task ActualizarAsync(int id, CrearMesaDTO dto);
        Task EliminarAsync(int id);
    }
}