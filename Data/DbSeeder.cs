using MiaApi.Models;

namespace MiaApi.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Utenti.Any())
                return;
            db.Utenti.Add(new Utente
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
            });
            db.SaveChanges();
        }
    }
}
