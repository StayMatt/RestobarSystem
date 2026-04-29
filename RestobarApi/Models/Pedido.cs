namespace RestobarApi.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime FechaApertura { get; set; } = DateTime.Now;
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Por Pagar, Pagado, Anulado
        public decimal TotalAcumulado { get; set; } = 0;

        // Relación con Mesa
        public int MesaId { get; set; }
        public Mesa? Mesa { get; set; }

        // Relación con Usuario (El mesero que abrió la cuenta)
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        // Relación de 1 a Muchos: Un pedido tiene muchos detalles
        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}
