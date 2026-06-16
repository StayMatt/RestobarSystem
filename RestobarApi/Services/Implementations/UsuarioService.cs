using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Data;
using RestobarApi.DTOs.Usuario;
using RestobarApi.Models;
using RestobarApi.Services.Interfaces;

namespace RestobarApi.Services.Implementations
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UsuarioService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UsuarioDTO>> ObtenerTodosAsync()
        {
            var usuarios = await _context.Usuarios.Include(u => u.Rol).ToListAsync();
            return _mapper.Map<IEnumerable<UsuarioDTO>>(usuarios);
        }

        public async Task<UsuarioDTO> CrearAsync(CrearUsuarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreCompleto))
                throw new ArgumentException("El nombre completo es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.Username))
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 4)
                throw new ArgumentException("La contraseña debe tener al menos 4 caracteres.");

            if (await _context.Usuarios.AnyAsync(u => u.Username == dto.Username))
                throw new ArgumentException("El nombre de usuario ya está en uso.");

            var usuario = new Usuario
            {
                NombreCompleto = dto.NombreCompleto,
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RolId = dto.RolId
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            await _context.Entry(usuario).Reference(u => u.Rol).LoadAsync();
            return _mapper.Map<UsuarioDTO>(usuario);
        }

        public async Task ActualizarAsync(int id, CrearUsuarioDTO dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) throw new KeyNotFoundException("Usuario no encontrado.");

            if (await _context.Usuarios.AnyAsync(u => u.Username == dto.Username && u.Id != id))
                throw new ArgumentException("El nombre de usuario ya está en uso.");

            usuario.NombreCompleto = dto.NombreCompleto;
            usuario.Username = dto.Username;
            usuario.RolId = dto.RolId;

            // Solo actualizar contraseña si se envió una nueva
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                if (dto.Password.Length < 4)
                    throw new ArgumentException("La contraseña debe tener al menos 4 caracteres.");
                usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) throw new KeyNotFoundException("Usuario no encontrado.");

            // Validar que no tenga pedidos asociados
            var tienePedidos = await _context.Pedidos.AnyAsync(p => p.UsuarioId == id);
            if (tienePedidos)
                throw new ArgumentException("No se puede eliminar: este usuario tiene pedidos registrados.");

            // Validar que no tenga movimientos de stock
            var tieneMovimientos = await _context.MovimientosStock.AnyAsync(m => m.UsuarioId == id);
            if (tieneMovimientos)
                throw new ArgumentException("No se puede eliminar: este usuario tiene movimientos de stock registrados.");

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}