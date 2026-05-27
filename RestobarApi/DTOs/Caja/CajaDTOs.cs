namespace RestobarApi.DTOs.Caja
{
    // Resumen del día (o rango de fechas)
    public class ResumenCajaDTO
    {
        public string Fecha { get; set; } = string.Empty;
        public int TotalPedidos { get; set; }
        public decimal TotalVentas { get; set; }
        public decimal TotalEfectivo { get; set; }
        public decimal TotalTarjeta { get; set; }
        public decimal TotalYape { get; set; }
        public List<VentaResumenDTO> Ventas { get; set; } = new();
    }

    // Cada pedido cerrado
    public class VentaResumenDTO
    {
        public int PedidoId { get; set; }
        public int MesaNumero { get; set; }
        public string Mesera { get; set; } = string.Empty;  // Quién abrió la mesa
        public string MetodoPago { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string HoraApertura { get; set; } = string.Empty;
        public string HoraCierre { get; set; } = string.Empty;
        public int CantidadItems { get; set; }
    }

    // Producto más vendido
    public class ProductoVendidoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public int CantidadVendida { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}
