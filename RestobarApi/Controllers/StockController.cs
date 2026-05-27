using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Stock;
using RestobarApi.Services.Interfaces;
using System.Security.Claims;

namespace RestobarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly IMovimientoStockService _stockService;
        private readonly AppDbContext _context;

        public StockController(IMovimientoStockService stockService, AppDbContext context)
        {
            _stockService = stockService;
            _context = context;
        }

        private async Task<int> GetUsuarioIdAsync()
        {
            // 1. Intentar claim NameIdentifier (tokens nuevos)
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                     ?? User.FindFirst("nameid")
                     ?? User.FindFirst("sub");

            if (claim != null && int.TryParse(claim.Value, out var id) && id > 0)
                return id;

            // 2. Fallback: buscar por username (tokens viejos sin NameIdentifier)
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            if (!string.IsNullOrEmpty(username))
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Username == username);
                if (usuario != null) return usuario.Id;
            }

            throw new UnauthorizedAccessException("No se pudo identificar al usuario. Por favor, cierre sesión y vuelva a iniciar.");
        }

        // POST api/Stock/{productoId}/reabastecer
        [HttpPost("{productoId}/reabastecer")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Reabastecer(int productoId, ReabastecerDTO dto)
        {
            try
            {
                var usuarioId = await GetUsuarioIdAsync();
                await _stockService.ReabastecerAsync(productoId, usuarioId, dto);
                return Ok(new { mensaje = "Producto reabastecido correctamente." });
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(new { mensaje = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        // POST api/Stock/{productoId}/ajustar
        [HttpPost("{productoId}/ajustar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Ajustar(int productoId, AjustarStockDTO dto)
        {
            try
            {
                var usuarioId = await GetUsuarioIdAsync();
                await _stockService.AjustarStockAsync(productoId, usuarioId, dto);
                return Ok(new { mensaje = "Stock ajustado correctamente." });
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(new { mensaje = ex.Message }); }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        // GET api/Stock/movimientos?productoId=5&limit=50
        [HttpGet("movimientos")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetMovimientos([FromQuery] int? productoId, [FromQuery] int? limit)
        {
            var movimientos = await _stockService.ObtenerMovimientosAsync(productoId, limit);
            return Ok(movimientos);
        }

        // GET api/Stock/movimientos/fecha?fecha=2026-05-26
        [HttpGet("movimientos/fecha")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetMovimientosPorFecha([FromQuery] DateTime fecha)
        {
            var movimientos = await _stockService.ObtenerMovimientosPorFechaAsync(fecha);
            return Ok(movimientos);
        }
    }
}
