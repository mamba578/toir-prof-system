using ApiClient.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Metadata.Internal;


namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenTypeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenTypeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public ActionResult<MaintenanceType> AllMaintenType(bool getAll = true)
        {
            var types = getAll ? _context.MaintenanceTypes.ToList() : _context.MaintenanceTypes.Where(x=>x.IsActive == true).ToList();
            return Ok(new
                {
                    success = true,
                    data = types,
                    message = "Получены все виды ТО"
                });
        }

        [HttpGet("{id}")]
        public ActionResult<MaintenanceType> GetById(int id)
        {
            var type = _context.MaintenanceTypes
                .Include(x=>x.MaintenanceSchedules)
                .Include(x=>x.WorkOrders)
                .Include(x=>x.StandartTimes)
                .FirstOrDefault(x=>x.Id == id);
            return type == null?
            NotFound(new
            {
                success = false,
                data = (object?)null,
                message = "Вид ТО не найден",
                error_code = "NOT_FOUND"
            })
            :Ok(new
                {
                    success = true,
                    data = type,
                    message = "Получена информация о конкретном виде ТО"
                });
        }

        [Authorize(Roles = "администратор,инженер по ТОиР")]
        [HttpPost("AddType")]
        public ActionResult<MaintenanceType> AddType(MaintenanceType newType)
        {
            bool exCode = _context.MaintenanceTypes.Any(x=>x.Code == newType.Code);
            if (exCode)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Вид ТО с таким кодом уже зарегистрирован в системе",
                    error_code = "CONFLICT"
                });
            }
            newType.IsActive = true;
            _context.MaintenanceTypes.Add(newType);
            _context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created,new
            {
                success = true,
                data = newType,
                message = "Новый Вид ТО зарегистрирован в системе"
            });
        }

        [Authorize(Roles = "администратор,инженер по ТОиР")]
        [HttpPut("UpdateType")]
        public ActionResult<MaintenanceType> UpdateType(MaintenanceType editType)
        {
            var currentType = _context.MaintenanceTypes.FirstOrDefault(x => x.Id == editType.Id);
            if(currentType == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Вид ТО не найдено",
                    error_code = "NOT_FOUND"
                });
            }

            currentType.IntervalValue = editType.IntervalValue;
            currentType.PlannedTime = editType.PlannedTime;
            currentType.NeedStop = editType.NeedStop;
            currentType.Title = editType.Title;
            currentType.Description = editType.Description;
            currentType.IntervalType = editType.IntervalType;
            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = currentType,
                message = "Вид ТО отредатирован"
            });
        }

        [Authorize(Roles = "администратор,инженер по ТОиР")]
        [HttpDelete("Deactivate")]
        public ActionResult<MaintenanceType> Deactivate(int id)
        {
            var delType = _context.MaintenanceTypes.FirstOrDefault(x => x.Id == id);
            if(delType == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Вид ТО не найден",
                    error_code = "NOT_FOUND"
                });
            }

            bool exSchedule = _context.MaintenanceSchedules.Any(x => x.IdMaintenance == id && (x.Status == "запланировано" || x.Status == "назначено" || x.Status == "выполняется"));
            if (exSchedule)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Нельзя деактивировать запись",
                    error_code = "CONFLICT"
                });
            }

            delType.IsActive = false;
            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = (object?)null,
                message = "Вид ТО деактивирован",
            });
        }
    }
}
