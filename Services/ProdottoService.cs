using MiaApi.Data;
using MiaApi.DTOs;
using MiaApi.Exceptions;
using MiaApi.Models;
using Microsoft.EntityFrameworkCore;
using MiaApi.Exceptions;

namespace MiaApi.Services
{
    public class ProdottoService : IProdottoService
    {
        private readonly AppDbContext _db;

        public ProdottoService(AppDbContext db)
        { 
            _db = db;
        }

        public async Task<ProdottoDto> CreateAsync(CreaProdottoDto dto)
        {
            var prodotto = new Prodotto
            {
                Nome = dto.Nome,
                Quantita = dto.Quantita,
                CategoriaId = dto.CategoriaId
            };

            _db.Prodotti.Add(prodotto);
            await _db.SaveChangesAsync();

            var categoria = await _db.Categorie.FindAsync(prodotto.CategoriaId);

            var risposta = new ProdottoDto
            {
                Id = prodotto.Id,
                Nome = prodotto.Nome,
                Quantita = prodotto.Quantita,
                CategoriaId = prodotto.CategoriaId,
                CategoriaNome = categoria?.Nome ?? ""
            };

            return risposta;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var prodotto = await _db.Prodotti.FindAsync(id);
            if (prodotto is null)
                throw new NotFoundException("Prodotto non trovato.");

            _db.Prodotti.Remove(prodotto);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<PagedResultDto<ProdottoDto>> GetAllAsync(int page, int pageSize)
        {
            var query = _db.Prodotti.AsQueryable();
            var total = await query.CountAsync();

            var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize) // Skip the items of previous pages
            .Take(pageSize)
            .Select(p => new ProdottoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Quantita = p.Quantita,
                CategoriaId = p.CategoriaId,
                CategoriaNome = p.Categoria.Nome
            })
            .ToListAsync();

            return new PagedResultDto<ProdottoDto>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProdottoDto?> GetByIdAsync(int id)
        {
            var prodotto = await _db.Prodotti.FindAsync(id);
            if (prodotto is null)
                throw new NotFoundException("Prodotto non trovato.");

            return new ProdottoDto
            {
                Id = prodotto.Id,
                Nome = prodotto.Nome,
                Quantita = prodotto.Quantita,
                CategoriaId = prodotto.CategoriaId,
                CategoriaNome = prodotto.Categoria.Nome
            };
        }

        public async Task<ProdottoDto?> UpdateAsync(int id, AggiornaProdottoDto dto)
        {
            var prodotto = await _db.Prodotti.FindAsync(id);
            if (prodotto is null)
                throw new NotFoundException("Prodotto non trovato.");

            prodotto.Nome = dto.Nome;
            prodotto.Quantita = dto.Quantita;
            prodotto.CategoriaId = dto.CategoriaId;

            await _db.SaveChangesAsync();

            var categoria = await _db.Categorie.FindAsync(prodotto.CategoriaId);

            var risposta = new ProdottoDto
            {
                Id = prodotto.Id,
                Nome = prodotto.Nome,
                Quantita = prodotto.Quantita,
                CategoriaId = prodotto.CategoriaId,
                CategoriaNome = categoria?.Nome ?? ""
            };

            return risposta;
        }
    }
}
