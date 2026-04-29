using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs;
using RestobarApi.Models;

namespace RestobarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        // --- 1. APERTURA DE MESA ---
        [HttpPost("abrir")]
        public async Task<ActionResult> AbrirMesa([FromBody] AperturaMesaDTO request)
        {
            var mesa = await _context.Mesas.FindAsync(request.MesaId);
            if (mesa == null) return NotFound("La mesa no existe.");
            if (mesa.Estado == "Ocupada") return BadRequest("La mesa ya está ocupada.");

            var nuevoPedido = new Pedido
            {
                MesaId = request.MesaId,
                UsuarioId = request.IdUsuario,
                FechaApertura = DateTime.Now,
                Estado = "Pendiente",
                TotalAcumulado = 0
            };

            // Cambiamos estado de mesa a ocupada
            mesa.Estado = "Ocupada";

            _context.Pedidos.Add(nuevoPedido);
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = "Mesa abierta", PedidoId = nuevoPedido.Id });
        }

        // --- 2. ENVÍO DE COMANDA (CON CONTROL DE STOCK Y TRANSACCIÓN) ---
        [HttpPost("comanda")]
        public async Task<ActionResult> EnviarComanda([FromBody] EnviarComandaDTO request)
        {
            // Iniciamos transacción para asegurar que si falla el stock, no se guarde nada
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var pedido = await _context.Pedidos.FindAsync(request.PedidoId);
                if (pedido == null || pedido.Estado != "Pendiente")
                    return BadRequest("El pedido no existe o ya fue cerrado/pagado.");

                decimal subtotalNuevosItems = 0;

                foreach (var item in request.Items)
                {
                    var producto = await _context.Productos.FindAsync(item.ProductoId);
                    if (producto == null || !producto.Activo) continue;

                    // --- NUEVA LÓGICA DE STOCK ---
                    if (producto.ControlaStock)
                    {
                        if (producto.StockActual < item.Cantidad)
                        {
                            return BadRequest($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.StockActual}");
                        }
                        // Descontamos la cantidad vendida
                        producto.StockActual -= item.Cantidad;
                    }
                    // -----------------------------

                    var nuevoDetalle = new DetallePedido
                    {
                        PedidoId = request.PedidoId,
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        PrecioUnit = producto.Precio,
                        Notas = item.Notas,
                        EstadoPrep = "Recibido"
                    };

                    _context.DetallesPedidos.Add(nuevoDetalle);
                    subtotalNuevosItems += (producto.Precio * item.Cantidad);
                }

                // Actualizamos el total del pedido
                pedido.TotalAcumulado += subtotalNuevosItems;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Confirmamos todos los cambios

                return Ok(new { Mensaje = "Comanda enviada y stock actualizado", TotalActual = pedido.TotalAcumulado });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(); // Si algo falla, regresamos el stock a como estaba
                return StatusCode(500, "Error interno al procesar la comanda.");
            }
        }

        // --- 3. PANTALLA DE PRODUCCIÓN (COCINA / BAR) ---
        [HttpGet("produccion/{area}")]
        public async Task<ActionResult> GetPendientesPorArea(string area)
        {
            if (area != "Cocina" && area != "Bar")
                return BadRequest("El área debe ser 'Cocina' o 'Bar'.");

            var pendientes = await _context.DetallesPedidos
                .Include(d => d.Producto)
                .Include(d => d.Pedido)
                    .ThenInclude(p => p.Mesa)
                .Where(d => d.Producto!.AreaDestino == area
                         && (d.EstadoPrep == "Recibido" || d.EstadoPrep == "Preparando"))
                .Select(d => new
                {
                    DetalleId = d.Id,
                    Mesa = d.Pedido!.Mesa!.Numero,
                    Producto = d.Producto!.Nombre,
                    Cantidad = d.Cantidad,
                    Notas = d.Notas,
                    Estado = d.EstadoPrep,
                    Hora = d.Pedido.FechaApertura.ToString("HH:mm")
                })
                .OrderBy(d => d.DetalleId)
                .ToListAsync();

            return Ok(pendientes);
        }

        // --- 4. ACTUALIZAR ESTADO DE PLATO (KDS) ---
        [HttpPut("detalle/{id}/estado")]
        public async Task<IActionResult> CambiarEstadoPreparacion(int id, [FromBody] string nuevoEstado)
        {
            var detalle = await _context.DetallesPedidos.FindAsync(id);
            if (detalle == null) return NotFound();

            var estadosValidos = new[] { "Recibido", "Preparando", "Listo", "Entregado" };
            if (!estadosValidos.Contains(nuevoEstado))
                return BadRequest("Estado no válido.");

            detalle.EstadoPrep = nuevoEstado;
            await _context.SaveChangesAsync();

            return Ok(new { Mensaje = $"Ítem actualizado a {nuevoEstado}" });
        }

        // --- 5. VER CUENTA (PARA CAJA) ---
        [HttpGet("{id}/cuenta")]
        public async Task<ActionResult> GetCuenta(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Mesa)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();

            return Ok(new
            {
                PedidoId = pedido.Id,
                Mesa = pedido.Mesa?.Numero,
                Total = pedido.TotalAcumulado,
                Items = pedido.Detalles.Select(d => new
                {
                    d.Producto?.Nombre,
                    d.Cantidad,
                    d.PrecioUnit,
                    Subtotal = d.Cantidad * d.PrecioUnit
                })
            });
        }

        // --- 6. CERRAR PEDIDO Y COBRAR ---
        [HttpPut("{id}/cerrar")]
        public async Task<IActionResult> CerrarPedido(int id, [FromBody] CierrePedidoDTO request)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Mesa)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null || pedido.Estado == "Pagado")
                return BadRequest("Pedido no válido para cierre.");

            // Registro del cierre
            pedido.Estado = "Pagado";

            // Liberación de la mesa
            if (pedido.Mesa != null)
            {
                pedido.Mesa.Estado = "Libre";
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Mensaje = $"Pedido pagado con {request.MetodoPago}. Mesa {pedido.Mesa?.Numero} liberada.",
                TotalCobrado = pedido.TotalAcumulado
            });
        }
    }
}