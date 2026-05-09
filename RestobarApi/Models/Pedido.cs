namespace RestobarApi.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime FechaApertura { get; set; } = DateTime.Now;
        public DateTime? FechaCierre { get; set; } // Fecha en la que se pagó

        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        public decimal TotalAcumulado { get; set; } = 0;
        public string? MetodoPago { get; set; } // Efectivo, Yape, Tarjeta...

        public int MesaId { get; set; }
        public Mesa? Mesa { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }

    public enum EstadoPedido
    {
        Pendiente,
        PorPagar,
        Pagado,
        Anulado
    }
}