using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MaterialController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("materials")]
        public ActionResult<Material> GetAll(string? storLoc, string? search, bool onlyLowStock = false)
        {
            var mats = _context.Materials.ToList();
            if (onlyLowStock)
            {
                mats = mats.Where(x=> x.StockQuantity <= x.MinQuantity).ToList();
            }
            if (!string.IsNullOrWhiteSpace(storLoc))
            {
                mats = mats.Where(x=> x.StorageLocation == storLoc).ToList();
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                mats = mats.Where(x => x.Article.ToLower().Contains(search.ToLower()) || x.Title.ToLower().Contains(search.ToLower())).ToList();
            }

            return Ok(new
                {
                    success = true,
                    data = mats,
                    message = "Данные о материалах получены"
                });
        }

        [HttpGet("{id}")]
        public ActionResult<Material> GetById(int id)
        {
            var curMat = _context.Materials
                .Include(x=> x.MaterialWriteoffs)
                    .ThenInclude(x => x.IdOrderNavigation)
                .FirstOrDefault(x => x.Id == id);
            if(curMat == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Материал по данному id не найден",
                    error_code = "NOT_FOUND"
                });
            }

            return Ok(new
            {
                success = true,
                data = curMat,
                message = "Получена информация о материале"
            });
        }

        [HttpPost("addMaterial")]
        public ActionResult<Material> Add(Material newMat)
        {
            bool exArt = _context.Materials.Any(x => x.Article == newMat.Article);
            if (exArt)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Артикул материала уже зарегистрирован в системе",
                    error_code = "CONFLICT"
                });
            }

            if(newMat.StockQuantity <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Общее количество материала должно быть больше нуля",
                    error_code = "BAD_REQUEST"
                });
            }
            if(newMat.MinQuantity < 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Минимальное количество материала должно быть больше или ровно нулю",
                    error_code = "BAD_REQUEST"
                });
            }

            _context.Materials.Add(newMat);
            _context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created,new
            {
                success = true,
                data = newMat,
                message = "Новый материал зарегистрирован в системе"
            });
        }

        [HttpPut("editMaterial")]
        public ActionResult<Material> EditMat(Material editMat)
        {
            var curMat = _context.Materials.FirstOrDefault(x => x.Id == editMat.Id);
            if(curMat == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Материал по данному id не найдено",
                    error_code = "NOT_FOUND"
                });
            }

            bool exArt = _context.Materials.Any(x => x.Article == editMat.Article && x.Id != editMat.Id);
            if (exArt)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Артикул материала уже зарегистрирован в системе",
                    error_code = "CONFLICT"
                });
            }
           
            if(editMat.StockQuantity < 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Общее количество материала не может быть меньше 0",
                    error_code = "BAD_REQUEST"
                });
            }

            if(editMat.MinQuantity < 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Минимальное количество материала не может быть меньше 0",
                    error_code = "BAD_REQUEST"
                });
            }


            curMat.Article = editMat.Article;
            curMat.Title = editMat.Title;
            curMat.Unit = editMat.Unit;
            curMat.StockQuantity = editMat.StockQuantity;
            curMat.MinQuantity = editMat.MinQuantity;
            curMat.StorageLocation = editMat.StorageLocation;
            curMat.Price = editMat.Price;
            curMat.Supplier = editMat.Supplier;
            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = curMat,
                message = "Данные о материале обновлены"
            });
        }
    }
}
