using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DsiTelefonRehberiDDD.Data;
using DsiTelefonRehberiDDD.Dtos;
using DsiTelefonRehberiDDD.Domain.Entities;
using DsiTelefonRehberiDDD.Application.Helpers;
using Microsoft.EntityFrameworkCore;

namespace DsiTelefonRehberiDDD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        //  Kayıt
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Bu kullanıcı adı zaten alınmış.");

            var role = _context.Roles.FirstOrDefault(r => r.Id == dto.RoleId);
            if (role == null)
                return BadRequest("Geçersiz RoleId.");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                RoleId = role.Id,
                EmployeeId = dto.EmployeeId //  ilişkilendirme
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Kayıt başarılı.");
        }

        // Giriş
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Username == dto.Username);

            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Kullanıcı adı veya şifre yanlış.");

            var token = GenerateToken(user);
            return Ok(new { token });
        }

        //  Token üretimi
        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),

                new Claim("role", user.Role.Name.ToLower()),
                new Claim(ClaimTypes.Role, user.Role.Name),
                

                //  roleId eklendi
                new Claim("roleId", user.RoleId.ToString())
            };

            if (user.EmployeeId.HasValue)
            {
                claims.Add(new Claim("EmployeeId", user.EmployeeId.Value.ToString()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
