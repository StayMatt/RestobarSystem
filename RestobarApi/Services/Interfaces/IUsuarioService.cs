using RestobarApi.DTOs.Usuario;

namespace RestobarApi.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDTO>> ObtenerTodosAsync();
        Task<UsuarioDTO> CrearAsync(CrearUsuarioDTO dto);
    }
}