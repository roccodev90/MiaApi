using MiaApi.DTOs;
using MiaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MiaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public ActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _authService.Login(dto);
            if (result is null)
                return Unauthorized(new { message = "Username o password errati." });
            return Ok(result);
        }

    }
}
