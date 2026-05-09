using RestobarApi.DTOs.Auth;

namespace RestobarApi.Services.Interfaces
{
    public interface IAuthService
    {
        // El controlador envía un LoginDTO, la interfaz DEBE recibir un LoginDTO
        Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
    }
}