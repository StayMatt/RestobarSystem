using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RestobarApi.DTOs.Mesa;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Controllers
{
    [Authorize] // Candado base
    [Route("api/[controller]")]
    [ApiController]
    public class MesasController : ControllerBase
    {
        private readonly IMesaService _mesaService;

        public MesasController(IMesaService mesaService)
        {
            _mesaService = mesaService;
        }

        // --- OPERACIONES DIARIAS (Mesera, Cajera, Admin) ---

        [HttpGet]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<ActionResult<IEnumerable<MesaDTO>>> GetMesas()
        {
            var mesas = await _mesaService.ObtenerTodasAsync();
            return Ok(mesas);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<ActionResult<MesaDTO>> GetMesa(int id)
        {
            try
            {
                var mesa = await _mesaService.ObtenerPorIdAsync(id);
                return Ok(mesa);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/estado")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] string nuevoEstado)
        {
            try
            {
                await _mesaService.CambiarEstadoAsync(id, nuevoEstado);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        // --- ZONA EXCLUSIVA (Solo Administrador) ---

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<MesaDTO>> PostMesa(CrearMesaDTO dto)
        {
            try
            {
                var nuevaMesa = await _mesaService.CrearAsync(dto);
                return CreatedAtAction(nameof(GetMesa), new { id = nuevaMesa.Id }, nuevaMesa);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/numero")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarNumero(int id, [FromBody] int nuevoNumero)
        {
            try
            {
                await _mesaService.CambiarNumeroAsync(id, nuevoNumero);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutMesa(int id, CrearMesaDTO dto)
        {
            try
            {
                await _mesaService.ActualizarAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteMesa(int id)
        {
            try
            {
                await _mesaService.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }
    }
}