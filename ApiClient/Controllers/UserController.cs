using System.Security.Cryptography;
using System.Text;
using ApiClient.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Differencing;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }
        
        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexStringLower(bytes);
        }

        [HttpGet("allUsers")]
        public ActionResult<User> AllUsers(int? roleId, int? workId, string? search, bool onlyActive = true)
        {
            var users = _context.Users.ToList();
            if(roleId != null)
            {
                users = users.Where(x => x.IdRole == roleId).ToList();
            }
            if(workId != null)
            {
                users = users.Where(x => x.IdWork == workId).ToList();
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(x => x.Email.ToLower().Contains(search.ToLower()) || x.Phone.Contains(search)).ToList();
            }
            if (onlyActive)
            {
                users = users.Where(x => x.IsActive).ToList();
            }

            return Ok(new
            {
                success = true,
                data = users,
                message = "Получены все пользователи"
            });
        } 

        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var curUser = _context.Users
                .Include(x => x.IdRoleNavigation)
                .Include(x => x.IdWorkNavigation)
                .Include(x => x.IdBrigadeNavigation)
                .FirstOrDefault(x => x.Id == id);
            if(curUser == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }
            return Ok(new
            {
                success = true,
                data = curUser,
                message = "Данные пользователя получены"
            });
        }

        [HttpPost("addUser")]
        public ActionResult<User> AddUser(User newUser)
        {
            if (string.IsNullOrWhiteSpace(newUser.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пароль обязателен",
                    error_code = "BAD_REQUEST"
                });
            }

            bool exEmail = !string.IsNullOrWhiteSpace(newUser.Email) && _context.Users.Any(x => x.Email == newUser.Email);
            bool exPhone = !string.IsNullOrWhiteSpace(newUser.Phone) && _context.Users.Any(x => x.Phone == newUser.Phone);

            if (exEmail || exPhone)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Email или номер телефона заняты",
                    error_code = "CONFLICT"
                });
            }

            bool exRole = _context.Roles.Any(x => x.Id == newUser.IdRole);
            bool exWork = newUser.IdWork == null || _context.Workshops.Any(x => x.Id == newUser.IdWork);
            bool exBrig = newUser.IdBrigade == null || _context.Brigades.Any(x => x.Id == newUser.IdBrigade);

            if (!exRole || !exWork || !exBrig)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Не найдена роль, цех или бригада",
                    error_code = "NOT_FOUND"
                });
            }

            newUser.Id = 0;
            newUser.IsActive = true;
            newUser.RegisterDate = DateTime.Now;
            newUser.Password = HashPassword(newUser.Password);

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                data = newUser,
                message = "Пользователь добавлен"
            });
        }


        [HttpPut("editUser")]
        public ActionResult<User> EditUser(User editUser)
        {
            var curUser = _context.Users.FirstOrDefault(x => x.Id == editUser.Id);
            if(curUser == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message ="Пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }
            bool exEmailPhone = _context.Users.Any(x => x.Email == editUser.Email || x.Phone == editUser.Phone);
            if (exEmailPhone)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Email или номер телефона заняты",
                    error_code = "CONFLICT"
                });
            }
            bool exRole = _context.Roles.Any(x => x.Id == editUser.IdRole);
            bool exWork = _context.Workshops.Any(x => x.Id == editUser.IdWork);
            bool exBrig = _context.WorkBrigades.Any(x => x.Id == editUser.IdBrigade);
            if(!exRole || !exWork || !exBrig)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Не найдена роль, цех или рабочая бригада",
                    error_code = "NOT_FOUND"
                });
            }

            curUser.Surname = editUser.Surname;
            curUser.Name = editUser.Name;
            curUser.Patronymic = editUser.Patronymic;
            curUser.Email = editUser.Email;
            curUser.Phone = editUser.Phone;
            curUser.Post = editUser.Post;
            curUser.IdRole = editUser.IdRole;
            curUser.IdWork = editUser.IdWork;
            curUser.IdBrigade = editUser.IdBrigade;

            if(curUser.Password != editUser.Password)
            {
                curUser.Password = HashPassword(editUser.Password);
            }

            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = curUser,
                message = "Информация о пользователе отредактирована"
            });
        }

        [HttpDelete("blockUser")]
        public ActionResult<User> BlockUser(int id)
        {
            var curUser = _context.Users.FirstOrDefault(x=>x.Id == id);
            if(curUser == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }
            curUser.IsActive = false;
            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = curUser,
                message = "Пользователь заблокирован"
            });
        }
    }
}
