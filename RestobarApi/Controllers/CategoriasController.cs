using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.Models;

namespace RestobarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            return await _context.Categorias.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
        {
            if (string.IsNullOrEmpty(categoria.Nombre))
                return BadRequest("El nombre es obligatorio.");

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return Ok(categoria);
        }
    }
}