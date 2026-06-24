using System.ComponentModel.DataAnnotations;

namespace MiaApi.DTOs
{
    public class CategoriaDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        public string Nome { get; set; } = "";
    }
}
