using System.ComponentModel.DataAnnotations;

namespace RestobarApi.DTOs.Categoria
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class CrearCategoriaDTO
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;
    }
}