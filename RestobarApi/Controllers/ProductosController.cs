using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.Models;

namespace RestobarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos (Lista completa con stock para el Admin)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.Include(p => p.Categoria).ToListAsync();
        }

        // GET: api/Productos/activos (Para el menú del mesero)
        [HttpGet("activos")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductosActivos()
        {
            // El mesero ve lo que está activo, y el frontend usará 'StockActual' 
            // para mostrar un aviso si se está agotando.
            return await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo == true)
                .ToListAsync();
        }

        // GET: api/Productos/alertas (Productos por debajo del stock mínimo)
        [HttpGet("alertas")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetAlertasStock()
        {
            return await _context.Productos
                .Where(p => p.ControlaStock && p.StockActual <= p.StockMinimo)
                .ToListAsync();
        }

        // POST: api/Productos (Creación con inventario inicial)
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            if (producto.Precio <= 0)
                return BadRequest("El precio debe ser mayor a 0.");

            if (producto.ControlaStock && producto.StockActual < 0)
                return BadRequest("El stock inicial no puede ser negativo.");

            if (producto.AreaDestino != "Cocina" && producto.AreaDestino != "Bar")
                return BadRequest("El Área de Destino debe ser 'Cocina' o 'Bar'.");

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductos), new { id = producto.Id }, producto);
        }

        // PUT: api/Productos/5/stock (Para REABASTECIMIENTO o ajustes manuales)
        [HttpPut("{id}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int cantidadNueva)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            if (cantidadNueva < 0)
                return BadRequest("El stock no puede ser negativo.");

            // Registramos el cambio
            producto.StockActual = cantidadNueva;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/Productos/5/estado (Activar/Desactivar del menú)
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarDisponibilidad(int id, [FromBody] bool activo)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            producto.Activo = activo;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PUT: api/Productos/5/precio (Cambio de precio para cuadre de caja futuro)
        [HttpPut("{id}/precio")]
        public async Task<IActionResult> CambiarPrecio(int id, [FromBody] decimal nuevoPrecio)
        {
            if (nuevoPrecio <= 0)
                return BadRequest("El precio debe ser mayor a 0.");

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            producto.Precio = nuevoPrecio;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}