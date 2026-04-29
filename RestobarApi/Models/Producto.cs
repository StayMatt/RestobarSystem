namespace RestobarApi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string AreaDestino { get; set; } = string.Empty; // Cocina o Bar

        // --- GESTIÓN DE INVENTARIO ---
        public int StockActual { get; set; } = 0;
        public int StockMinimo { get; set; } = 5; // Para alertas de reposición

        // No todo descuenta stock de la misma forma (ej. el hielo no se cuenta, la cerveza sí)
        public bool ControlaStock { get; set; } = true;

        public bool Activo { get; set; } = true;

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}
