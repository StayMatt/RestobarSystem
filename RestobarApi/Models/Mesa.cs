namespace RestobarApi.Models
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Estado { get; set; } = "Libre"; // Libre o Ocupada
    }
}
