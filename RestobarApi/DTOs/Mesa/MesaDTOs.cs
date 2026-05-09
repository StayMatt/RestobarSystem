namespace RestobarApi.DTOs.Mesa
{
    // Lo que enviamos al frontend
    public class MesaDTO
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public DateTime? HoraApertura { get; set; }
        public DateTime? HoraCierre { get; set; }
        public string Estado { get; set; } = string.Empty; // Lo enviaremos como texto
        public int Capacidad { get; set; }
        public string? Observaciones { get; set; }

        // AGREGADO: Para saber qué pedido está vivo en esta mesa
        public int? PedidoActivoId { get; set; }
    }

    // Lo que recibimos al crear una mesa nueva (SE QUEDA IGUAL)
    public class CrearMesaDTO
    {
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string? Observaciones { get; set; }
    }
}