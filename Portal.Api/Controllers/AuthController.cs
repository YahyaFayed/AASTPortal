using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using portal.Domain.Entities;
using Portal.Api.Data;
using PortalSystem.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Portal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly PortalDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(PortalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == request.Username && a.PasswordHash == request.Password);

            if (admin != null)
            {
                var token = GenerateJwtToken(admin.Username, "Admin");

                var session = new Session
                {
                    UserId = admin.Username,
                    Role = "Admin",
                    Token = token,
                    CreatedAt = DateTime.UtcNow,
                    Expiry = DateTime.UtcNow.AddHours(4)
                };

                _context.Sessions.Add(session);
                await _context.SaveChangesAsync();

                return Ok(new { token, role = "Admin" });
            }

            if (int.TryParse(request.Username, out int regNum))
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.RegNum == regNum && s.PasswordHash == request.Password);

                if (student == null)
                    return Unauthorized("Invalid username or password.");

                var token = GenerateJwtToken(student.RegNum.ToString(), "Student");

                var session = new Session
                {
                    UserId = student.RegNum.ToString(),
                    Role = "Student",
                    Token = token,
                    CreatedAt = DateTime.UtcNow,
                    Expiry = DateTime.UtcNow.AddHours(4)
                };

                _context.Sessions.Add(session);
                await _context.SaveChangesAsync();

                return Ok(new { token, role = "Student" });
            }

            return Unauthorized("Invalid username or password.");
        }

        [HttpGet("validate/{token}")]
        public async Task<IActionResult> ValidateSession(string token)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Token == token && s.Expiry > DateTime.UtcNow);

            if (session == null)
                return Unauthorized("Session expired or not found.");

            return Ok(new { session.UserId, session.Role });
        }

        [HttpDelete("logout/{token}")]
        public async Task<IActionResult> Logout(string token)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(s => s.Token == token);
            if (session != null)
            {
                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();
            }

            return Ok("Logged out successfully.");
        }

        private string GenerateJwtToken(string userId, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId),
                    new Claim(ClaimTypes.Role, role)
                },
                expires: DateTime.UtcNow.AddHours(4),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
