using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ApiClient.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexStringLower(bytes);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public ActionResult<User> Login(string email, string password)
        {
            string passwordHash = HashPassword(password);
            var user = _context.Users.Include(x=>x.IdRoleNavigation).FirstOrDefault(x => x.Email == email && x.Password == passwordHash);
            if(user == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Неверный логин или пароль",
                    error_code = "UNAUTHORIZED"
                });
            }

            if (!user.IsActive)
            {
                return StatusCode(403, new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь заблокирован",
                    error_code = "FORBIDDEN"
                });
            }

            // СОЗДАНИЕ JWT-ТОКЕНА
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SSuperPuperGreatKey2027_32Charts"));
            
            var token = new Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Claims = new Dictionary<string, object>
                {
                    [ClaimTypes.NameIdentifier] = user.Id,
                    [ClaimTypes.Role] = user.IdRoleNavigation.Title,
                    ["work_id"] = user.IdWork ?? 0
                },
                Expires = DateTime.UtcNow.AddHours(12),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            });

            return Ok(new
            {
                success = true,
                data = new {token, user.Id, user.Surname, user.Name, Role = user.IdRoleNavigation.Title, user.IdWork},
                message = "Успешный вход"
            });
        }

        [Authorize]
        [HttpGet("me")]
        public ActionResult<User> GetMe()
        {
            // Читаем ID пользователя из claims токена
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Некоретный токен авторизации",
                    error_code = "UNAUTHORIZED"
                });
            }

            // поиск пользователя в бд
            var user = _context.Users
                .Include(x => x.IdRoleNavigation)
                .Include(x => x.IdBrigadeNavigation)
                .Include(x => x.IdWorkNavigation)
                .FirstOrDefault(x => x.Id == userId);
            
            if(user == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }

            if (!user.IsActive)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь заблокирован",
                    error_code = "FORBIDDEN"
                });
            }

            return Ok(new
            {
                success = true,
                data = new
                {
                    user.Id,
                    user.Surname,
                    user.Name,
                    user.Patronymic,
                    user.Email,
                    user.Phone,
                    user.Post,
                    Role = user.IdRoleNavigation.Title,
                    user.IdWork,
                    WorkShopTitle = user.IdWorkNavigation?.Title,
                    user.IdBrigade,
                    BrigadeTitle = user.IdBrigadeNavigation?.Title
                },
                message = "Данные текущего пользователя получены"
            });
        }
    }
}
