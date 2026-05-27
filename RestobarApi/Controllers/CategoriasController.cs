using Microsoft.AspNetCore.Mvc;
using RestobarApi.DTOs.Categoria;
using RestobarApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RestobarApi.Controllers
{
    [Authorize] // Candado base: Cualquier usuario logueado puede entrar aquí
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // Todos pueden ver las categorías
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategorias()
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            return Ok(categorias);
        }

        // SOLO el Administrador puede crear categorías
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<CategoriaDTO>> PostCategoria(CrearCategoriaDTO dto)
        {
            try
            {
                var nuevaCategoria = await _categoriaService.CrearAsync(dto);
                return Ok(nuevaCategoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutCategoria(int id, CrearCategoriaDTO dto)
        {
            try
            {
                await _categoriaService.ActualizarAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            try
            {
                await _categoriaService.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }
    }
}