using System.ComponentModel.DataAnnotations;

namespace RestobarApi.DTOs.Pedido
{
    // 1. Para que el mesero abra una mesa
    public class AperturaMesaDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la mesa es requerido.")]
        public int MesaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El ID del usuario es requerido.")]
        public int UsuarioId { get; set; }
    }

    // 2. Para que el mesero envíe los platos a preparar
    public class EnviarComandaDTO
    {
        public int PedidoId { get; set; }

        [MinLength(1, ErrorMessage = "Debe haber al menos un ítem en la comanda.")]
        public List<ItemComandaDTO> Items { get; set; } = new List<ItemComandaDTO>();
    }

    public class ItemComandaDTO
    {
        public int ProductoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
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
        [Required(ErrorMessage = "El método de pago es obligatorio.")]
        public string MetodoPago { get; set; } = string.Empty; // Ej: Efectivo, Tarjeta, Yape/Plin
    }
}