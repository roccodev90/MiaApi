using MiaApi.DTOs;

namespace MiaApi.Services
{
    public interface IProdottoService
    {
        Task<PagedResultDto<ProdottoDto>> GetAllAsync(int page, int pageSize);
        Task<ProdottoDto?> GetByIdAsync(int id);
        Task<ProdottoDto> CreateAsync(CreaProdottoDto dto);
        Task<ProdottoDto?> UpdateAsync(int id, AggiornaProdottoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
