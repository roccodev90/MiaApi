using MiaApi.Data;
using MiaApi.DTOs;
using MiaApi.Exceptions;
using MiaApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiaApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public LoginResponseDto? Login(LoginDto dto)
        {
            var utente = _db.Utenti.FirstOrDefault(u => u.Username == dto.Username);
            // 2. Utente non trovato
            if (utente is null)
                return null;

            // 3. Password sbagliata
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, utente.PasswordHash))
                return null;

            // 4. Tutto ok → genera token e restituisci risposta
            return new LoginResponseDto
            {
                Token = GenerateToken(utente),
                Username = utente.Username
            };

        }

        private string GenerateToken(Utente utente)
        {
            var key = new SymmetricSecurityKey(
               Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, utente.Username)
            };

            var token = new JwtSecurityToken(
               issuer: _config["Jwt:Issuer"],
               audience: _config["Jwt:Audience"],
               claims: claims,
               expires: DateTime.UtcNow.AddHours(8),
               signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
