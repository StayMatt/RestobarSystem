namespace RestobarApi.Models
{
    public class MovimientoStock
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // Venta, Reabastecimiento, Ajuste, Merma
        public string TipoMovimiento { get; set; } = string.Empty;

        public int CantidadAnterior { get; set; }
        public int CantidadNueva { get; set; }
        public int Diferencia { get; set; } // positivo = ingreso, negativo = salida

        public string? Motivo { get; set; }

        // Si fue por venta, referencia al pedido
        public int? PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public DateTime FechaMovimiento { get; set; } = DateTime.Now;
    }
}
