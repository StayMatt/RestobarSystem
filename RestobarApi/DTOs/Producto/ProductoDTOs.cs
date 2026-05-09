namespace RestobarApi.DTOs.Producto
{
    // Lo que enviamos al Frontend (React)
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
        public decimal Costo { get; set; }
        public decimal Precio { get; set; }
        public string AreaDestino { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool ControlaStock { get; set; }
        public bool Activo { get; set; }

        // En lugar del ID, mandamos el nombre de la categoría para que sea fácil de leer en React
        public string CategoriaNombre { get; set; } = string.Empty;
    }

    // Lo que recibimos cuando el Admin crea un producto nuevo
    public class CrearProductoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
        public decimal Costo { get; set; }
        public decimal Precio { get; set; }
        public string AreaDestino { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public bool ControlaStock { get; set; }
        public int CategoriaId { get; set; }
    }
}