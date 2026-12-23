using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiClient.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrigadeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BrigadeController(AppDbContext context){
            _context = context;
        }

        [HttpGet("allBrigade")]
        public ActionResult<Brigade> AllBrigade(int? idWork, bool? isMobile)
        {
            var brigades = _context.Brigades
                .Include(x=> x.WorkBrigades).ThenInclude(x=>x.IdWorkNavigation)
                .AsEnumerable();
            if(idWork != null)
            {
                brigades = brigades.Where( x => x.WorkBrigades.Any(x => x.IdWork == idWork));
            }
            if(isMobile != null)
            {
                brigades = brigades.Where(x => x.IsMobile == isMobile);
            }
            return Ok(new{
                success = true,
                data = brigades,
                message = "Получены все рабочие бригады"
            });
        }

        [HttpGet("{id}")]
        public ActionResult<Brigade> GetById(int id)
        {
            var curBr = _context.Brigades
                .Include(x => x.Users)
                .Include(x => x.WorkBrigades).ThenInclude(x => x.IdWorkNavigation)
                .Include(x => x.WorkOrders)
                .FirstOrDefault(x=>x.Id == id);

            if(curBr == null)
            {
                return NotFound(new
                {
                    success = false,
                    data =(object?) null,
                    message = "Рабочая бригада не найдена по id",
                    error_code = "NOT_FOUND"
                });
            }
            return Ok(new
            {
                success = true,
                data = curBr,
                message = "Получена информация о рабочей бригаде"
            });
        }

        [HttpPost("addBrigade")]
        public ActionResult<Brigade> AddBrigade(Brigade newBr)
        {
            bool exCode = _context.Brigades.Any(x => x.Code == newBr.Code);
            if (exCode)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Код рабочей бригады занят",
                    error_code = "CONFLICT"
                });
            }
            bool exTitle = _context.Brigades.Any(x => x.Title == newBr.Title);
            if (exTitle)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Название рабочей бригады занято",
                    error_code = "CONFLICT"
                });
            }

            _context.Brigades.Add(newBr);
            _context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                data = newBr,
                message = "Новая рабочая бригада зарегистрирована!"
            });
        }

        [HttpPut("editBrigade")]
        public ActionResult<Brigade> EditBrigade(Brigade editBr)
        {
            var curBr = _context.Brigades.FirstOrDefault(x => x.Id == editBr.Id);
            if(curBr == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Рабочая бригада не найдена",
                    error_code = "NOT_FOUND"
                });
            }
            bool exCode = _context.Brigades.Any(x => x.Code == editBr.Code && x.Id != editBr.Id);
            if (exCode)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Код рабочей бригады занят",
                    error_code = "CONFLICT"
                });
            }
            bool exTitle = _context.Brigades.Any(x => x.Title == editBr.Title && x.Id != editBr.Id);
            if (exTitle)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Название рабочей бригады занято",
                    error_code = "CONFLICT"
                });
            }

            curBr.Code = editBr.Code;
            curBr.Title = editBr.Title;
            curBr.Specialization = editBr.Specialization;
            curBr.IsMobile = editBr.IsMobile;

            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = (object?)null,
                message = "Данные о рабочей бригады изменены"
            });
       }
    }
}
