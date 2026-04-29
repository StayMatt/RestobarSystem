namespace RestobarApi.Models
{
    public class DetallePedido
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnit { get; set; }

        // Nullable porque no siempre hay notas (ej. "Sin cebolla")
        public string? Notas { get; set; }

        public string EstadoPrep { get; set; } = "Recibido"; // Recibido, Preparando, Listo, Entregado

        // Relación con Pedido
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        // Relación con Producto
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
    }
}
