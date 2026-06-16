using System.ComponentModel.DataAnnotations;

namespace RestobarApi.DTOs.Usuario
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    public class CrearUsuarioDTO
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public int RolId { get; set; }
    }
}