namespace MiaApi.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        // Una categoria ha molti prodotti
        public List<Prodotto> Prodotti { get; set; } = new();
    }
}
