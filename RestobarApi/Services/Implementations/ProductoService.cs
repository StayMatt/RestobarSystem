using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Producto;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class ProductoService : IProductoService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductoService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductoDTO>> ObtenerTodosAsync()
        {
            var productos = await _context.Productos.Include(p => p.Categoria).ToListAsync();
            return _mapper.Map<IEnumerable<ProductoDTO>>(productos);
        }

        public async Task<IEnumerable<ProductoDTO>> ObtenerActivosAsync()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ProductoDTO>>(productos);
        }

        public async Task<IEnumerable<ProductoDTO>> ObtenerAlertasStockAsync()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.ControlaStock && p.StockActual <= p.StockMinimo)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ProductoDTO>>(productos);
        }

        public async Task<ProductoDTO> CrearAsync(CrearProductoDTO dto)
        {
            // Validaciones sacadas del controlador
            if (dto.Precio <= 0) throw new ArgumentException("El precio debe ser mayor a 0.");
            if (dto.ControlaStock && dto.StockActual < 0) throw new ArgumentException("El stock inicial no puede ser negativo.");
            if (dto.AreaDestino != "Cocina" && dto.AreaDestino != "Bar") throw new ArgumentException("El Área de Destino debe ser 'Cocina' o 'Bar'.");

            var producto = _mapper.Map<Producto>(dto);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            await _context.Entry(producto).Reference(p => p.Categoria).LoadAsync();
            return _mapper.Map<ProductoDTO>(producto);
        }

        public async Task ActualizarStockAsync(int id, int cantidadNueva)
        {
            if (cantidadNueva < 0) throw new ArgumentException("El stock no puede ser negativo.");

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            producto.StockActual = cantidadNueva;
            await _context.SaveChangesAsync();
        }

        public async Task CambiarDisponibilidadAsync(int id, bool activo)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            producto.Activo = activo;
            await _context.SaveChangesAsync();
        }

        public async Task CambiarPrecioAsync(int id, decimal nuevoPrecio)
        {
            if (nuevoPrecio <= 0) throw new ArgumentException("El precio debe ser mayor a 0.");

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            producto.Precio = nuevoPrecio;
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) throw new KeyNotFoundException("Producto no encontrado.");

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }
    }
}