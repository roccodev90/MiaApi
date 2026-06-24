using System.ComponentModel.DataAnnotations;

namespace MiaApi.DTOs
{
    public class CreaCategoriaDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        public string Nome { get; set; } = "";
    }
}
