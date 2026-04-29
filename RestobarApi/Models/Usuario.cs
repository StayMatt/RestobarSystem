namespace RestobarApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Llave foránea y relación de navegación hacia Rol
        public int RolId { get; set; }
        public Rol? Rol { get; set; }
    }
}
