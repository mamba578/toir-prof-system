using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class WorkshopsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkshopsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<Workshop> GetWorkshops()
        {
            var works = _context.Workshops
                .Select(w => new
                {
                    w.Id,
                    w.Title,
                    w.Description,
                    EquipmentCount = w.Equipment.Count(e => !e.IsDelete)
                }).ToList();
            return Ok(new
            {
                success = true,
                data = works,
                message = "Данные о цехах получены"
            });
        }

        [HttpGet("{id}")]     
        public ActionResult<Workshop> GetById(int id)
        {
            var work = _context.Workshops
                .Include(x=>x.Equipment)
                .Include(x=>x.WorkBrigades).ThenInclude(x=>x.IdBrigadeNavigation)
                .FirstOrDefault(x => x.Id == id);
            if(work == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Цех под данный id не найден",
                    error_code = "NOT_FOUND"
                });
            }
            return Ok(new
            {
                success = true,
                data = work,
                message = "Данные о цехе получены"
            });
        }  
    }
}
