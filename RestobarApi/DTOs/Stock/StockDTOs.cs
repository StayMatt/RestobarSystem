namespace RestobarApi.DTOs.Stock
{
    // Request: reabastecer un producto
    public class ReabastecerDTO
    {
        public int Cantidad { get; set; }      // Cuánto agregar
        public string Motivo { get; set; } = string.Empty; // Por qué
    }

    // Request: ajustar stock manualmente
    public class AjustarStockDTO
    {
        public int CantidadNueva { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }

    // Response: un movimiento de stock
    public class MovimientoStockDTO
    {
        public int Id { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string UsuarioNombre { get; set; } = string.Empty;
        public string TipoMovimiento { get; set; } = string.Empty;
        public int CantidadAnterior { get; set; }
        public int CantidadNueva { get; set; }
        public int Diferencia { get; set; }
        public string? Motivo { get; set; }
        public int? PedidoId { get; set; }
        public string FechaMovimiento { get; set; } = string.Empty;
        public string HoraMovimiento { get; set; } = string.Empty;
    }
}
