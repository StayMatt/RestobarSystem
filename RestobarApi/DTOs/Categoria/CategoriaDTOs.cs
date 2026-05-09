namespace RestobarApi.DTOs.Categoria
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class CrearCategoriaDTO
    {
        public string Nombre { get; set; } = string.Empty;
    }
}