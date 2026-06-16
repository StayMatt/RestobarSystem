using Microsoft.AspNetCore.Mvc;
using RestobarApi.DTOs.Producto;
using RestobarApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RestobarApi.Controllers
{
    [Authorize] // Candado base
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        // --- LECTURA DEL MENÚ (Operativos y Admin) ---

        [HttpGet]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetProductos()
        {
            var productos = await _productoService.ObtenerTodosAsync();
            return Ok(productos);
        }

        [HttpGet("activos")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetProductosActivos()
        {
            var productos = await _productoService.ObtenerActivosAsync();
            return Ok(productos);
        }

        // --- GESTIÓN E INVENTARIO (Solo Administrador) ---

        [HttpGet("alertas")]
        [Authorize(Roles = "Administrador")] // El Admin revisa qué falta comprar
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetAlertasStock()
        {
            var productos = await _productoService.ObtenerAlertasStockAsync();
            return Ok(productos);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<ProductoDTO>> PostProducto(CrearProductoDTO dto)
        {
            try
            {
                var nuevoProducto = await _productoService.CrearAsync(dto);
                return Ok(nuevoProducto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<ProductoDTO>> PutProducto(int id, CrearProductoDTO dto)
        {
            try
            {
                var producto = await _productoService.ActualizarAsync(id, dto);
                return Ok(producto);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/stock")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int cantidadNueva)
        {
            try
            {
                await _productoService.ActualizarStockAsync(id, cantidadNueva);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/estado")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarDisponibilidad(int id, [FromBody] bool activo)
        {
            try
            {
                await _productoService.CambiarDisponibilidadAsync(id, activo);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/precio")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarPrecio(int id, [FromBody] decimal nuevoPrecio)
        {
            try
            {
                await _productoService.CambiarPrecioAsync(id, nuevoPrecio);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                await _productoService.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }
    }
}