using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Pedido;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class PedidoService : IPedidoService
    {
        private readonly AppDbContext _context;
        private readonly IMovimientoStockService _stockService;

        public PedidoService(AppDbContext context, IMovimientoStockService stockService)
        {
            _context = context;
            _stockService = stockService;
        }

        public async Task<object> AbrirMesaAsync(AperturaMesaDTO request)
        {
            var mesa = await _context.Mesas.FindAsync(request.MesaId);
            if (mesa == null) throw new KeyNotFoundException("La mesa no existe.");

            // Usamos el Enum correspondiente
            if (mesa.Estado == EstadoMesa.Ocupada)
                throw new ArgumentException("La mesa ya está ocupada.");

            var nuevoPedido = new Pedido
            {
                MesaId = request.MesaId,
                UsuarioId = request.UsuarioId,
                FechaApertura = DateTime.Now,
                Estado = EstadoPedido.Pendiente, // Usamos el Enum
                TotalAcumulado = 0
            };

            mesa.Estado = EstadoMesa.Ocupada;
            mesa.HoraApertura = DateTime.Now;

            _context.Pedidos.Add(nuevoPedido);
            await _context.SaveChangesAsync();

            return new { Mensaje = "Mesa abierta", PedidoId = nuevoPedido.Id };
        }

        public async Task<object> EnviarComandaAsync(EnviarComandaDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var pedido = await _context.Pedidos.FindAsync(request.PedidoId);
                if (pedido == null || pedido.Estado != EstadoPedido.Pendiente)
                    throw new ArgumentException("El pedido no existe o ya fue cerrado/pagado.");

                decimal subtotalNuevosItems = 0;

                foreach (var item in request.Items)
                {
                    var producto = await _context.Productos.FindAsync(item.ProductoId);
                    if (producto == null || !producto.Activo) continue;

                    if (producto.ControlaStock)
                    {
                        if (producto.StockActual < item.Cantidad)
                        {
                            throw new ArgumentException($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.StockActual}");
                        }
                        producto.StockActual -= item.Cantidad;
                        // Registrar movimiento de stock por venta
                        await _stockService.RegistrarVentaAsync(producto.Id, item.Cantidad, request.PedidoId);
                    }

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

                pedido.TotalAcumulado += subtotalNuevosItems;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new { Mensaje = "Comanda enviada y stock actualizado", TotalActual = pedido.TotalAcumulado };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<PendienteKDSDTO>> GetPendientesPorAreaAsync(string area)
        {
            if (area != "Cocina" && area != "Bar")
                throw new ArgumentException("El área debe ser 'Cocina' o 'Bar'.");

            var pendientes = await _context.DetallesPedidos
                .Include(d => d.Producto)
                .Include(d => d.Pedido)
                    .ThenInclude(p => p.Mesa)
                .Where(d => d.Producto!.AreaDestino == area
                         && (d.EstadoPrep == "Recibido" || d.EstadoPrep == "Preparando"))
                .Select(d => new PendienteKDSDTO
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

            return pendientes;
        }

        public async Task CambiarEstadoPreparacionAsync(int id, string nuevoEstado)
        {
            var detalle = await _context.DetallesPedidos.FindAsync(id);
            if (detalle == null) throw new KeyNotFoundException("Ítem no encontrado.");

            var estadosValidos = new[] { "Recibido", "Preparando", "Listo", "Entregado" };
            if (!estadosValidos.Contains(nuevoEstado))
                throw new ArgumentException("Estado no válido.");

            detalle.EstadoPrep = nuevoEstado;
            await _context.SaveChangesAsync();
        }

        public async Task<object> GetCuentaAsync(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Mesa)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) throw new KeyNotFoundException("Pedido no encontrado.");

            return new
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
            };
        }

        // Métodos de pago válidos
        private static readonly string[] MetodosPagoValidos = { "Efectivo", "Tarjeta", "Yape/Plin" };

        public async Task<object> CerrarPedidoAsync(int id, CierrePedidoDTO request)
        {
            // Validar método de pago
            if (!MetodosPagoValidos.Contains(request.MetodoPago))
                throw new ArgumentException($"Método de pago no válido. Use: {string.Join(", ", MetodosPagoValidos)}");

            var pedido = await _context.Pedidos
                .Include(p => p.Mesa)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null || pedido.Estado == EstadoPedido.Pagado || pedido.Estado == EstadoPedido.Anulado)
                throw new ArgumentException("Pedido no válido para cierre.");

            pedido.Estado = EstadoPedido.Pagado;
            pedido.MetodoPago = request.MetodoPago;
            pedido.FechaCierre = DateTime.Now;

            if (pedido.Mesa != null)
            {
                pedido.Mesa.Estado = EstadoMesa.Libre;
                pedido.Mesa.HoraCierre = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return new
            {
                Mensaje = $"Pedido pagado con {request.MetodoPago}. Mesa {pedido.Mesa?.Numero} liberada.",
                TotalCobrado = pedido.TotalAcumulado
            };
        }
        public async Task<IEnumerable<PendienteKDSDTO>> GetListosPorPedidoAsync(int pedidoId)
        {
            // Filtramos los detalles que pertenecen a este pedido en específico
            // y cuyo estado de preparación sea exactamente "Listo"
            var listos = await _context.DetallesPedidos
                .Include(d => d.Producto)
                .Include(d => d.Pedido)
                    .ThenInclude(p => p.Mesa)
                .Where(d => d.PedidoId == pedidoId && d.EstadoPrep == "Listo")
                .Select(d => new PendienteKDSDTO
                {
                    DetalleId = d.Id,
                    Mesa = d.Pedido!.Mesa!.Numero,
                    Producto = d.Producto!.Nombre,
                    Cantidad = d.Cantidad,
                    Notas = d.Notas,
                    Estado = d.EstadoPrep,
                    Hora = d.Pedido.FechaApertura.ToString("HH:mm")
                })
                .ToListAsync();

            return listos;
        }
    }
}
