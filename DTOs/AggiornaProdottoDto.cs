using System.ComponentModel.DataAnnotations;

namespace MiaApi.DTOs
{
    public class AggiornaProdottoDto
    {
        [Required(ErrorMessage = "Il nome è obbligatorio.")]
        public string Nome { get; set; } = "";
        [Range(1, int.MaxValue, ErrorMessage = "La quantità deve essere maggiore di zero.")]
        public int Quantita { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La categoria è obbligatoria.")]
        public int CategoriaId { get; set; }
    }
}
