namespace RestobarApi.DTOs.Pedido
{
    // 1. Para que el mesero abra una mesa
    public class AperturaMesaDTO
    {
        public int MesaId { get; set; }
        public int UsuarioId { get; set; }
    }

    // 2. Para que el mesero envíe los platos a preparar
    public class EnviarComandaDTO
    {
        public int PedidoId { get; set; }
        public List<ItemComandaDTO> Items { get; set; } = new List<ItemComandaDTO>();
    }

    public class ItemComandaDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string? Notas { get; set; }
    }

    // 3. Para las pantallas KDS de los Cocineros y Bartenders
    public class PendienteKDSDTO
    {
        public int DetalleId { get; set; }
        public int Mesa { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string? Notas { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
    }

    // 4. Para que el cajero cierre la cuenta
    public class CierrePedidoDTO
    {
        public string MetodoPago { get; set; } = string.Empty; // Ej: Efectivo, Visa, Yape
    }
}