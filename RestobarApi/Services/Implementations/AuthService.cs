using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestobarApi.Data;
using RestobarApi.DTOs.Auth;
using RestobarApi.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RestobarApi.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
        {
            // Buscamos al usuario por username
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");

            bool isPasswordValid = false;
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Si la contraseña guardada está en texto plano antiguo, lanzará esta excepción.
                if (usuario.PasswordHash == dto.Password)
                {
                    isPasswordValid = true;
                    // Actualizar el hash automáticamente para futuras sesiones
                    usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                    await _context.SaveChangesAsync();
                }
            }

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos.");

            // Generación del Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Username),
                    new Claim(ClaimTypes.Role, usuario.Rol!.Nombre),
                    new Claim("NombreCompleto", usuario.NombreCompleto)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new AuthResponseDTO
            {
                Token = tokenHandler.WriteToken(token),
                UsuarioId = usuario.Id,
                Username = usuario.Username,
                NombreUsuario = usuario.NombreCompleto,
                Rol = usuario.Rol.Nombre
            };
        }
    }
}