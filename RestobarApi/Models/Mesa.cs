namespace RestobarApi.Models
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public DateTime? HoraApertura { get; set; }
        public DateTime? HoraCierre { get; set; }
        public EstadoMesa Estado { get; set; } = EstadoMesa.Libre;
        public int Capacidad { get; set; }
        public string? Observaciones { get; set; }
    }
    public enum EstadoMesa
    {
        Libre,
        Ocupada,
        Reservada
    }
}
