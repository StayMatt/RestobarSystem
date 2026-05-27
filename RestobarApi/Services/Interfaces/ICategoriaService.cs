using RestobarApi.DTOs.Categoria;

namespace RestobarApi.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDTO>> ObtenerTodasAsync();
        Task<CategoriaDTO> CrearAsync(CrearCategoriaDTO dto);
        Task ActualizarAsync(int id, CrearCategoriaDTO dto);
        Task EliminarAsync(int id);
    }
}