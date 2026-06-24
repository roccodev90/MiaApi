using MiaApi.DTOs;

namespace MiaApi.Services
{
    public interface IAuthService
    {
        LoginResponseDto? Login(LoginDto dto);
    }
}
