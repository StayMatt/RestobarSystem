using System.ComponentModel.DataAnnotations;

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
        [Range(1, int.MaxValue, ErrorMessage = "El número de mesa debe ser mayor a 0.")]
        public int Numero { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La capacidad debe ser mayor a 0.")]
        public int Capacidad { get; set; }
        public string? Observaciones { get; set; }
    }
}