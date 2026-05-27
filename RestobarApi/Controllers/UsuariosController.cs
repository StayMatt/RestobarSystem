using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RestobarApi.DTOs.Usuario;
using RestobarApi.Services.Interfaces;
using RestobarApi.DTOs.Auth;
using RestobarApi.Services.Implementations;


namespace RestobarApi.Controllers
{
    [Authorize(Roles = "Administrador")] // CANDADO VIP: Solo el dueño/admin
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDTO>>> GetUsuarios()
        {
            return Ok(await _usuarioService.ObtenerTodosAsync());
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDTO>> PostUsuario(CrearUsuarioDTO dto)
        {
            try
            {
                var nuevoUsuario = await _usuarioService.CrearAsync(dto);
                return Ok(nuevoUsuario);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, CrearUsuarioDTO dto)
        {
            try
            {
                await _usuarioService.ActualizarAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            try
            {
                await _usuarioService.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }
    }
}