using MiaApi.DTOs;

namespace MiaApi.Services
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> GetAllAsync();
        Task<CategoriaDto?> GetByIdAsync(int id);
        Task<CategoriaDto> CreateAsync(CreaCategoriaDto dto);
        //Task<ProdottoDto?> UpdateAsync(int id, AggiornaProdottoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
