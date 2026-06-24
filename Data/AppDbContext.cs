using MiaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MiaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Prodotto> Prodotti => Set<Prodotto>();
        public DbSet<Categoria> Categorie => Set<Categoria>();
        public DbSet<Utente> Utenti => Set<Utente>();
    }
}
