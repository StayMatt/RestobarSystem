using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Caja;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class CajaService : ICajaService
    {
        private readonly AppDbContext _context;

        public CajaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResumenCajaDTO> ObtenerResumenRangoAsync(DateTime desde, DateTime hasta)
        {
            var inicio = desde.Date;
            var fin = hasta.Date.AddDays(1); // incluir todo el último día

            var pedidosCerrados = await _context.Pedidos
                .Include(p => p.Mesa)
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                .Where(p => p.Estado == EstadoPedido.Pagado
                         && p.FechaCierre.HasValue
                         && p.FechaCierre.Value >= inicio
                         && p.FechaCierre.Value < fin)
                .OrderByDescending(p => p.FechaCierre)
                .ToListAsync();

            var ventas = pedidosCerrados.Select(p => new VentaResumenDTO
            {
                PedidoId = p.Id,
                MesaNumero = p.Mesa?.Numero ?? 0,
                Mesera = p.Usuario?.NombreCompleto ?? "—",
                MetodoPago = p.MetodoPago ?? "—",
                Total = p.TotalAcumulado,
                HoraApertura = p.FechaApertura.ToString("HH:mm"),
                HoraCierre = p.FechaCierre?.ToString("dd/MM HH:mm") ?? "—",
                CantidadItems = p.Detalles.Count
            }).ToList();

            return new ResumenCajaDTO
            {
                Fecha = inicio == fin.AddDays(-1)
                    ? inicio.ToString("dd/MM/yyyy")
                    : $"{inicio:dd/MM/yyyy} - {fin.AddDays(-1):dd/MM/yyyy}",
                TotalPedidos = pedidosCerrados.Count,
                TotalVentas = pedidosCerrados.Sum(p => p.TotalAcumulado),
                TotalEfectivo = pedidosCerrados.Where(p => p.MetodoPago == "Efectivo").Sum(p => p.TotalAcumulado),
                TotalTarjeta = pedidosCerrados.Where(p => p.MetodoPago == "Tarjeta").Sum(p => p.TotalAcumulado),
                TotalYape = pedidosCerrados.Where(p => p.MetodoPago == "Yape/Plin").Sum(p => p.TotalAcumulado),
                Ventas = ventas
            };
        }

        public async Task<IEnumerable<ProductoVendidoDTO>> ObtenerTopProductosRangoAsync(DateTime desde, DateTime hasta, int top = 10)
        {
            var inicio = desde.Date;
            var fin = hasta.Date.AddDays(1);

            return await _context.DetallesPedidos
                .Include(d => d.Producto)
                .Include(d => d.Pedido)
                .Where(d => d.Pedido!.Estado == EstadoPedido.Pagado
                         && d.Pedido.FechaCierre.HasValue
                         && d.Pedido.FechaCierre.Value >= inicio
                         && d.Pedido.FechaCierre.Value < fin)
                .GroupBy(d => new { d.ProductoId, d.Producto!.Nombre })
                .Select(g => new ProductoVendidoDTO
                {
                    Nombre = g.Key.Nombre,
                    CantidadVendida = g.Sum(d => d.Cantidad),
                    TotalRecaudado = g.Sum(d => d.Cantidad * d.PrecioUnit)
                })
                .OrderByDescending(p => p.CantidadVendida)
                .Take(top)
                .ToListAsync();
        }
    }
}
