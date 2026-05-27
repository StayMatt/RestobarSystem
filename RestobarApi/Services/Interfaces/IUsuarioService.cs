using RestobarApi.DTOs.Usuario;

namespace RestobarApi.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> ObtenerTodosAsync();
        Task<UsuarioDTO> CrearAsync(CrearUsuarioDTO dto);
        Task ActualizarAsync(int id, CrearUsuarioDTO dto);
        Task EliminarAsync(int id);
    }
}