using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CajaController : ControllerBase
    {
        private readonly ICajaService _cajaService;

        public CajaController(ICajaService cajaService)
        {
            _cajaService = cajaService;
        }

        // GET api/Caja/resumen?desde=2026-05-01&hasta=2026-05-26
        // Si no se pasa nada, usa "hoy"
        [HttpGet("resumen")]
        [Authorize(Roles = "Administrador,Cajera")]
        public async Task<IActionResult> GetResumen([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var d = desde ?? DateTime.Today;
            var h = hasta ?? d;
            var resumen = await _cajaService.ObtenerResumenRangoAsync(d, h);
            return Ok(resumen);
        }

        // GET api/Caja/top-productos?desde=2026-05-01&hasta=2026-05-26&top=10
        [HttpGet("top-productos")]
        [Authorize(Roles = "Administrador,Cajera")]
        public async Task<IActionResult> GetTopProductos([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] int? top)
        {
            var d = desde ?? DateTime.Today;
            var h = hasta ?? d;
            var productos = await _cajaService.ObtenerTopProductosRangoAsync(d, h, top ?? 10);
            return Ok(productos);
        }
    }
}
