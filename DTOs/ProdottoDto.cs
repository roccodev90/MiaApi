namespace MiaApi.DTOs
{
    public class ProdottoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int Quantita { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = "";
    }
}
