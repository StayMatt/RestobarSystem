namespace RestobarApi.DTOs
{
    public class AperturaMesaDTO
    {
        public int MesaId { get; set; }
        public int IdUsuario { get; set; }
    }

    public class EnviarComandaDTO
    {
        public int PedidoId { get; set; }
        public List<ItemComandaDTO> Items { get; set; } = new();
    }

    public class ItemComandaDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string? Notas { get; set; }
    }

    public class CierrePedidoDTO
    {
        public string MetodoPago { get; set; } = "Efectivo"; // Efectivo, Yape, Plin, Tarjeta
    }
}