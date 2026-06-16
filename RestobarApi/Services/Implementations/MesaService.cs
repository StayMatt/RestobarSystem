using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Mesa;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class MesaService : IMesaService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public MesaService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MesaDTO>> ObtenerTodasAsync()
        {
            // 1. Obtenemos y mapeamos las mesas
            var mesas = await _context.Mesas.ToListAsync();
            var mesasDto = _mapper.Map<List<MesaDTO>>(mesas);

            // 2. CORRECCIÓN: Usamos comparaciones directas con el Enum del modelo
            var pedidosActivos = await _context.Pedidos
                .Where(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.PorPagar)
                .Select(p => new { p.MesaId, p.Id })
                .ToListAsync();

            // 3. Cruzamos la información en memoria
            foreach (var dto in mesasDto)
            {
                // Validación segura para el string del DTO (que viene de AutoMapper)
                if (!string.IsNullOrEmpty(dto.Estado) && !dto.Estado.Equals("Libre", StringComparison.OrdinalIgnoreCase))
                {
                    var pedidoDeLaMesa = pedidosActivos.FirstOrDefault(p => p.MesaId == dto.Id);
                    if (pedidoDeLaMesa != null)
                    {
                        dto.PedidoActivoId = pedidoDeLaMesa.Id;
                    }
                }
            }

            return mesasDto;
        }

        public async Task<MesaDTO> ObtenerPorIdAsync(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) throw new KeyNotFoundException("Mesa no encontrada.");

            var dto = _mapper.Map<MesaDTO>(mesa);

            // Validación segura
            if (!string.IsNullOrEmpty(dto.Estado) && !dto.Estado.Equals("Libre", StringComparison.OrdinalIgnoreCase))
            {
                var pedidoActivo = await _context.Pedidos
                    .Where(p => p.MesaId == id && (p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.PorPagar))
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefaultAsync();

                if (pedidoActivo != null)
                {
                    dto.PedidoActivoId = pedidoActivo.Id;
                }
            }

            return dto;
        }

        public async Task<MesaDTO> CrearAsync(CrearMesaDTO dto)
        {
            if (dto.Numero <= 0) throw new ArgumentException("El número de mesa debe ser mayor a 0.");

            var existe = await _context.Mesas.AnyAsync(m => m.Numero == dto.Numero);
            if (existe) throw new ArgumentException("Ya existe una mesa con ese número.");

            var mesa = _mapper.Map<Mesa>(dto);
            mesa.Estado = EstadoMesa.Libre;

            _context.Mesas.Add(mesa);
            await _context.SaveChangesAsync();

            return _mapper.Map<MesaDTO>(mesa);
        }

        public async Task CambiarEstadoAsync(int id, string nuevoEstado)
        {
            if (string.IsNullOrEmpty(nuevoEstado))
                throw new ArgumentException("El estado no puede estar vacío.");

            if (!Enum.TryParse<EstadoMesa>(nuevoEstado, true, out var estadoEnum))
                throw new ArgumentException("Estado inválido. Solo se permite: Libre, Ocupada o Reservada.");

            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) throw new KeyNotFoundException("Mesa no encontrada.");

            mesa.Estado = estadoEnum;
            await _context.SaveChangesAsync();
        }

        public async Task CambiarNumeroAsync(int id, int nuevoNumero)
        {
            if (nuevoNumero <= 0) throw new ArgumentException("El número debe ser mayor a 0.");

            var existe = await _context.Mesas.AnyAsync(m => m.Numero == nuevoNumero && m.Id != id);
            if (existe) throw new ArgumentException("Ya existe una mesa con ese número.");

            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) throw new KeyNotFoundException("Mesa no encontrada.");

            mesa.Numero = nuevoNumero;
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(int id, CrearMesaDTO dto)
        {
            if (dto.Numero <= 0) throw new ArgumentException("El número de mesa debe ser mayor a 0.");

            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) throw new KeyNotFoundException("Mesa no encontrada.");

            if (dto.Numero != mesa.Numero)
            {
                var existe = await _context.Mesas.AnyAsync(m => m.Numero == dto.Numero && m.Id != id);
                if (existe) throw new ArgumentException("Ya existe una mesa con ese número.");
            }

            mesa.Numero = dto.Numero;
            mesa.Capacidad = dto.Capacidad;
            mesa.Observaciones = dto.Observaciones;
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) throw new KeyNotFoundException("Mesa no encontrada.");

            // Validar que no tenga pedidos asociados
            var tienePedidos = await _context.Pedidos.AnyAsync(p => p.MesaId == id);
            if (tienePedidos)
                throw new ArgumentException("No se puede eliminar: esta mesa tiene pedidos registrados. Elimine los pedidos primero.");

            _context.Mesas.Remove(mesa);
            await _context.SaveChangesAsync();
        }
    }
}