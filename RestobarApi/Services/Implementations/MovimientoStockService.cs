using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Stock;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class MovimientoStockService : IMovimientoStockService
    {
        private readonly AppDbContext _context;

        public MovimientoStockService(AppDbContext context)
        {
            _context = context;
        }

        public async Task ReabastecerAsync(int productoId, int usuarioId, ReabastecerDTO dto)
        {
            if (dto.Cantidad <= 0)
                throw new ArgumentException("La cantidad a reabastecer debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(dto.Motivo))
                throw new ArgumentException("Debe indicar el motivo del reabastecimiento.");

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            var anterior = producto.StockActual;
            producto.StockActual += dto.Cantidad;

            var movimiento = new MovimientoStock
            {
                ProductoId = productoId,
                UsuarioId = usuarioId,
                TipoMovimiento = "Reabastecimiento",
                CantidadAnterior = anterior,
                CantidadNueva = producto.StockActual,
                Diferencia = dto.Cantidad,
                Motivo = dto.Motivo,
                FechaMovimiento = DateTime.Now
            };

            _context.MovimientosStock.Add(movimiento);
            await _context.SaveChangesAsync();
        }

        public async Task AjustarStockAsync(int productoId, int usuarioId, AjustarStockDTO dto)
        {
            if (dto.CantidadNueva < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
            if (string.IsNullOrWhiteSpace(dto.Motivo))
                throw new ArgumentException("Debe indicar el motivo del ajuste.");

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            var anterior = producto.StockActual;
            producto.StockActual = dto.CantidadNueva;

            var movimiento = new MovimientoStock
            {
                ProductoId = productoId,
                UsuarioId = usuarioId,
                TipoMovimiento = "Ajuste",
                CantidadAnterior = anterior,
                CantidadNueva = dto.CantidadNueva,
                Diferencia = dto.CantidadNueva - anterior,
                Motivo = dto.Motivo,
                FechaMovimiento = DateTime.Now
            };

            _context.MovimientosStock.Add(movimiento);
            await _context.SaveChangesAsync();
        }

        public async Task RegistrarVentaAsync(int productoId, int cantidad, int pedidoId)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) return;

            var pedido = await _context.Pedidos.FindAsync(pedidoId);
            var usuarioId = pedido?.UsuarioId;

            // Si por alguna razón no se encuentra el usuario, buscamos un admin u omitimos para no dar error FK
            if (usuarioId == null)
            {
                var admin = await _context.Usuarios.FirstOrDefaultAsync();
                if (admin != null) usuarioId = admin.Id;
                else return; // no se puede registrar sin usuario válido en DB
            }

            var movimiento = new MovimientoStock
            {
                ProductoId = productoId,
                UsuarioId = usuarioId.Value, // Sistema o usuario que abrió pedido
                TipoMovimiento = "Venta",
                CantidadAnterior = producto.StockActual + cantidad, // antes del decremento
                CantidadNueva = producto.StockActual,
                Diferencia = -cantidad,
                Motivo = $"Venta - Pedido #{pedidoId}",
                PedidoId = pedidoId,
                FechaMovimiento = DateTime.Now
            };

            _context.MovimientosStock.Add(movimiento);
            // No SaveChanges aquí — el caller (PedidoService) maneja la transacción
        }

        public async Task<IEnumerable<MovimientoStockDTO>> ObtenerMovimientosAsync(int? productoId = null, int? limit = 50)
        {
            var query = _context.MovimientosStock
                .Include(m => m.Producto)
                .Include(m => m.Usuario)
                .AsQueryable();

            if (productoId.HasValue)
                query = query.Where(m => m.ProductoId == productoId.Value);

            return await query
                .OrderByDescending(m => m.FechaMovimiento)
                .Take(limit ?? 50)
                .Select(m => new MovimientoStockDTO
                {
                    Id = m.Id,
                    ProductoNombre = m.Producto!.Nombre,
                    UsuarioNombre = m.Usuario!.NombreCompleto,
                    TipoMovimiento = m.TipoMovimiento,
                    CantidadAnterior = m.CantidadAnterior,
                    CantidadNueva = m.CantidadNueva,
                    Diferencia = m.Diferencia,
                    Motivo = m.Motivo,
                    PedidoId = m.PedidoId,
                    FechaMovimiento = m.FechaMovimiento.ToString("dd/MM/yyyy"),
                    HoraMovimiento = m.FechaMovimiento.ToString("HH:mm:ss")
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimientoStockDTO>> ObtenerMovimientosPorFechaAsync(DateTime fecha)
        {
            var inicio = fecha.Date;
            var fin = inicio.AddDays(1);

            return await _context.MovimientosStock
                .Include(m => m.Producto)
                .Include(m => m.Usuario)
                .Where(m => m.FechaMovimiento >= inicio && m.FechaMovimiento < fin)
                .OrderByDescending(m => m.FechaMovimiento)
                .Select(m => new MovimientoStockDTO
                {
                    Id = m.Id,
                    ProductoNombre = m.Producto!.Nombre,
                    UsuarioNombre = m.Usuario!.NombreCompleto,
                    TipoMovimiento = m.TipoMovimiento,
                    CantidadAnterior = m.CantidadAnterior,
                    CantidadNueva = m.CantidadNueva,
                    Diferencia = m.Diferencia,
                    Motivo = m.Motivo,
                    PedidoId = m.PedidoId,
                    FechaMovimiento = m.FechaMovimiento.ToString("dd/MM/yyyy"),
                    HoraMovimiento = m.FechaMovimiento.ToString("HH:mm:ss")
                })
                .ToListAsync();
        }
    }
}
