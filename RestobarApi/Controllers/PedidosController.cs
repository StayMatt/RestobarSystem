using Microsoft.AspNetCore.Mvc;
using RestobarApi.DTOs.Pedido;
using RestobarApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace RestobarApi.Controllers
{
    [Authorize] // Candado base
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        // --- SALA Y ATENCIÓN ---

        [HttpPost("abrir")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")] // La cajera o mesera pueden asignar la mesa
        public async Task<IActionResult> AbrirMesa([FromBody] AperturaMesaDTO request)
        {
            try
            {
                var resultado = await _pedidoService.AbrirMesaAsync(request);
                return Ok(resultado);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPost("comanda")]
        [Authorize(Roles = "Administrador,Mesera")] // Solo quien atiende la mesa manda los platos
        public async Task<IActionResult> EnviarComanda([FromBody] EnviarComandaDTO request)
        {
            try
            {
                var resultado = await _pedidoService.EnviarComandaAsync(request);
                return Ok(resultado);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
            catch (Exception) { return StatusCode(500, new { mensaje = "Error interno al procesar la comanda." }); }
        }

        // --- COCINA Y BAR (PANTALLAS KDS) ---

        [HttpGet("produccion/{area}")]
        [Authorize(Roles = "Administrador,Cocinero,Bartender")] // Exclusivo para las áreas de preparación
        public async Task<IActionResult> GetPendientesPorArea(string area)
        {
            try
            {
                var pendientes = await _pedidoService.GetPendientesPorAreaAsync(area);
                return Ok(pendientes);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        [HttpPut("detalle/{id}/estado")]
        [Authorize(Roles = "Administrador,Cocinero,Bartender,Mesera")] // Preparadores dicen "Listo", Mesera dice "Entregado"
        public async Task<IActionResult> CambiarEstadoPreparacion(int id, [FromBody] string nuevoEstado)
        {
            try
            {
                await _pedidoService.CambiarEstadoPreparacionAsync(id, nuevoEstado);
                return Ok(new { Mensaje = $"Ítem actualizado a {nuevoEstado}" });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        // --- CAJA Y PAGOS ---

        [HttpGet("{id}/cuenta")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")] // La mesera pide la precuenta para llevarla a la mesa
        public async Task<IActionResult> GetCuenta(int id)
        {
            try
            {
                var cuenta = await _pedidoService.GetCuentaAsync(id);
                return Ok(cuenta);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { mensaje = ex.Message }); }
        }

        [HttpPut("{id}/cerrar")]
        [Authorize(Roles = "Administrador,Cajera")] // ¡CANDADO ESTRICTO! Solo la cajera o el admin reciben dinero y liberan la mesa
        public async Task<IActionResult> CerrarPedido(int id, [FromBody] CierrePedidoDTO request)
        {
            try
            {
                var resultado = await _pedidoService.CerrarPedidoAsync(id, request);
                return Ok(resultado);
            }
            catch (ArgumentException ex) { return BadRequest(new { mensaje = ex.Message }); }
        }

        // GET: /api/Pedidos/{id}/listos - Mesera ve que platos estan listos para entregar
        [HttpGet("{id}/listos")]
        [Authorize(Roles = "Administrador,Cajera,Mesera")]
        public async Task<IActionResult> GetListosPorPedido(int id)
        {
            try
            {
                var listos = await _pedidoService.GetListosPorPedidoAsync(id);
                return Ok(listos);
            }
            catch (Exception ex) { return BadRequest(new { mensaje = ex.Message }); }
        }
    }
}
