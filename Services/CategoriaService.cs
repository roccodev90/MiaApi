using MiaApi.Data;
using MiaApi.DTOs;
using MiaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MiaApi.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _db;
        public CategoriaService(AppDbContext db)
        { 
            _db = db;
        }
        public async Task<CategoriaDto> CreateAsync(CreaCategoriaDto dto)
        {
            var categoria = new Categoria
            {
                Nome = dto.Nome,
            };

            _db.Categorie.Add(categoria);
            await _db.SaveChangesAsync();

            var risposta = new CategoriaDto
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
            };

            return risposta;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _db.Categorie.FindAsync(id);
            if (categoria is null)
                throw new ArgumentException("nessuna categoria è stata trovata");

            _db.Categorie.Remove(categoria);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<List<CategoriaDto>> GetAllAsync()
        {
            return await _db.Categorie
            .Select(c => new CategoriaDto { Id = c.Id, Nome = c.Nome })
            .ToListAsync();
        }

        public async Task<CategoriaDto?> GetByIdAsync(int id)
        {
            var prodotto = await _db.Categorie.FindAsync(id);
            if (prodotto is null)
                return null;

            return new CategoriaDto
            {
                Id = prodotto.Id,
                Nome = prodotto.Nome,
            };
        }
    }
}
