using Microsoft.AspNetCore.Mvc;
using RestobarApi.DTOs.Auth;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDTO>> Login([FromBody] LoginDTO request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                // Devolvemos un código 401 si las credenciales fallan
                return Unauthorized(new { mensaje = ex.Message });
            }
        }
    }
}