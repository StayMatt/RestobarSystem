using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.Models;

namespace RestobarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MesasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MesasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Mesas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mesa>>> GetMesas()
        {
            return await _context.Mesas.ToListAsync();
        }

        // ✅ GET: api/Mesas/1  (NUEVO)
        [HttpGet("{id}")]
        public async Task<ActionResult<Mesa>> GetMesa(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);

            if (mesa == null)
                return NotFound();

            return mesa;
        }

        // POST: api/Mesas
        [HttpPost]
        public async Task<ActionResult<Mesa>> PostMesa(Mesa mesa)
        {
            // ✅ Validación: número obligatorio
            if (mesa.Numero <= 0)
                return BadRequest("El número de mesa debe ser mayor a 0.");

            // ✅ Validación: evitar duplicados
            var existe = await _context.Mesas
                .AnyAsync(m => m.Numero == mesa.Numero);

            if (existe)
                return BadRequest("Ya existe una mesa con ese número.");

            // ✅ Valor por defecto (por si no envían estado)
            if (string.IsNullOrEmpty(mesa.Estado))
                mesa.Estado = "Libre";

            _context.Mesas.Add(mesa);
            await _context.SaveChangesAsync();

            // ✅ Corregido: ahora apunta al GET por ID
            return CreatedAtAction(nameof(GetMesa), new { id = mesa.Id }, mesa);
        }

        // PUT: api/Mesas/5/estado
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] string nuevoEstado)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null)
                return NotFound();

            // ✅ Validación de estado
            if (string.IsNullOrEmpty(nuevoEstado))
                return BadRequest("El estado no puede estar vacío.");

            if (nuevoEstado != "Libre" && nuevoEstado != "Ocupada")
                return BadRequest("Estado inválido. Solo se permite: Libre u Ocupada.");

            mesa.Estado = nuevoEstado;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ DELETE: api/Mesas/1 (NUEVO)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMesa(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null)
                return NotFound();

            _context.Mesas.Remove(mesa);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        // PUT: api/Mesas/5/numero
        [HttpPut("{id}/numero")]
        public async Task<IActionResult> CambiarNumero(int id, [FromBody] int nuevoNumero)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null)
                return NotFound();

            // ✅ Validación
            if (nuevoNumero <= 0)
                return BadRequest("El número debe ser mayor a 0.");

            // ✅ Evitar duplicados
            var existe = await _context.Mesas
                .AnyAsync(m => m.Numero == nuevoNumero && m.Id != id);

            if (existe)
                return BadRequest("Ya existe una mesa con ese número.");

            mesa.Numero = nuevoNumero;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}