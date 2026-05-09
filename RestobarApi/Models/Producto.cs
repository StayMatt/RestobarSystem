namespace RestobarApi.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; } // NUEVO
        public string? ImagenUrl { get; set; } // NUEVO

        public decimal Costo { get; set; } // NUEVO: Lo que le cuesta al restobar
        public decimal Precio { get; set; } // Lo que paga el cliente

        public string AreaDestino { get; set; } = string.Empty;

        // --- GESTIÓN DE INVENTARIO ---
        public int StockActual { get; set; } = 0;
        public int StockMinimo { get; set; } = 5;
        public bool ControlaStock { get; set; } = true;
        public bool Activo { get; set; } = true;

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}