using DevLancer.Api.Data;              // ApplicationDbContext
using DevLancer.Api.DTOs;              // LoginRequest, RegisterRequest, AuthResponse
using DevLancer.Api.Models;            // User
using DevLancer.Api.Services;          // IJwtService
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DevLancer.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IJwtService _jwt;

        public AuthController(ApplicationDbContext db, IJwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterDto req)
        {
            if (await _db.Users.AnyAsync(u => u.Email == req.Email))
                return Conflict(new { message = "El correo ya está registrado" });

            var user = new User
            {
                Email = req.Email,
                PasswordHash = Hash(req.Password),
                Role = "User",
                Name = req.Name,
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = _jwt.GenerateToken(user);
            return Ok(new AuthResponse { Token = token, UserId = user.Id, Email = user.Email, Name = user.Name });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginDto req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || user.PasswordHash != Hash(req.Password))
                return Unauthorized(new { message = "Credenciales inválidas" });

            var token = _jwt.GenerateToken(user);
            return Ok(new AuthResponse { Token = token, UserId = user.Id, Email = user.Email, Name = user.Name });
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }
    }
}
