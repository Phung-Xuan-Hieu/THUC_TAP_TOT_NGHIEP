using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models.DTOs;
using Asm1C5_nqa.Services.JwtService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Asm1C5_nqa.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(u =>
                    u.Username == dto.Username &&
                    u.Password == dto.Password &&
                    u.IsActive == true);

            if (user == null)
                return Unauthorized("Sai tài khoản hoặc mật khẩu");

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                role = user.Role,
                username = user.Username
            });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                userId,
                username,
                role
            });
        }

        [Authorize(Roles = "admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok("Chỉ admin mới vào được 😎");
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok("Bạn đã đăng nhập 😎");
        }

        [HttpPost("token")]
        public string GetToken(string username, string password)
        {
            using (var client = new HttpClient())
            {
                var loginData = new
                {
                    username = username,
                    password = password
                };

                var json = JsonSerializer.Serialize(loginData);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = client.PostAsync("https://localhost:7146/api/Auth/login", content).Result;

                if (!response.IsSuccessStatusCode)
                    return null;

                var result = response.Content.ReadAsStringAsync().Result;

                var doc = JsonDocument.Parse(result);

                return doc.RootElement.GetProperty("token").GetString();
            }
        }
    }
}
