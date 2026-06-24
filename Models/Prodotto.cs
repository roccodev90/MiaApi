namespace MiaApi.Models
{
    public class Prodotto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int Quantita { get; set; }

        // Chiave esterna — punta alla categoria
        public int CategoriaId { get; set; }

        // Navigazione — oggetto categoria collegato
        public Categoria Categoria { get; set; } = null!;
    }
}
