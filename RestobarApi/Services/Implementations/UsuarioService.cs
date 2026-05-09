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
            // Validamos que el nombre de usuario no esté repetido
            if (await _context.Usuarios.AnyAsync(u => u.Username == dto.Username))
                throw new ArgumentException("El nombre de usuario ya está en uso.");

            var usuario = _mapper.Map<Usuario>(dto);
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // Cargamos el rol para devolver el DTO bonito
            await _context.Entry(usuario).Reference(u => u.Rol).LoadAsync();
            return _mapper.Map<UsuarioDTO>(usuario);
        }
    }
}