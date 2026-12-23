using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchedulesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SchedulesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("getSchedule")]
        public ActionResult<MaintenanceSchedule> GetAll(int? idEq, int? idWork, DateOnly? date, string? status)
        {
            var schedules = _context.MaintenanceSchedules
                .Include(x => x.IdBrigadeNavigation)
                    .ThenInclude(x => x.WorkBrigades)
                    .ThenInclude(x =>x.IdWorkNavigation)
                .Where(x => x.IsDelete == false)
                .AsEnumerable();
            if(idEq != null)
            {
                schedules = schedules.Where(x => x.IdEquipment == idEq);
            }
            if(idWork != null)
            {
                schedules = schedules.Where(x => x.IdEquipmentNavigation.IdWork == idWork);
            }
            if(date != null)
            {
                schedules = schedules.Where(x => x.PlannedDate == date);
            }
            if(status != null)
            {
                schedules = schedules.Where(x => x.Status == status);
            }

            return Ok(new
            {
                success = true,
                data = schedules,
                message = "Данные о графике планового ТО"
            });
        } 

        [HttpGet("{id}")]
        public ActionResult<MaintenanceSchedule> GetById (int id)
        {
            var curSch = _context.MaintenanceSchedules
                .Include(x=>x.IdBrigadeNavigation)
                .Include(x=>x.IdEquipmentNavigation)
                .Include(x=>x.IdMaintenanceNavigation)
                .Include(x=>x.WorkOrders)
                .FirstOrDefault(x => x.Id == id);
            if(curSch == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Информация о графике не найдена",
                    error_code = "NOT_FOUND"
                });
            }

            return Ok(new{
                success = true,
                data = curSch,
                message = "Информация о товаре получена"
            });
        }

        [HttpGet("upcomming")]
        public ActionResult<MaintenanceSchedule> GetUpcomming(int days = 7, int? idWork = null)
        {
            if(days <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Количество дней должно быть больше нуля",
                    error_code = "BAD_REQUEST"
                });
            }

            var today = DateOnly.FromDateTime(DateTime.Now);
            var endDay = today.AddDays(days);

            var query = _context.MaintenanceSchedules
                .Include(x => x.IdEquipmentNavigation)
                .Include(x => x.IdBrigadeNavigation)
                .Include(x => x.IdMaintenanceNavigation)
                .Where(x => !x.IsDelete 
                    && (x.Status == "запланировано" || x.Status == "назначено")
                    && x.PlannedDate >= today
                    && x.PlannedDate <= endDay);
            
            if(idWork != null)
            {
                query = query.Where(x => x.IdEquipmentNavigation.IdWork == idWork);
            }

            var list = query
                .OrderBy(x => x.PlannedDate)
                .Select(x => new
                {
                    x.Id,
                    x.PlannedDate,
                    DayLeft = x.PlannedDate.DayNumber - today.DayNumber,
                    x.Status,
                    Equipment = new {x.IdEquipmentNavigation.Id, x.IdEquipmentNavigation.InventoryNumber, x.IdEquipmentNavigation.Title},
                    MaintenanceType = x.IdMaintenanceNavigation.Title,
                    Brigade = x.IdBrigadeNavigation != null ? x.IdBrigadeNavigation.Title : "не назначена"
                })
                .ToList();

            return Ok(new
            {
                success = true,
                data = list,
                message = $"Получено ТО на ближайщие {days} дней"
            });
        }

        [HttpGet("overdue")]
        public ActionResult<MaintenanceSchedule> GetOverdue(int? idWork = null)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var query = _context.MaintenanceSchedules
                .Include(x => x.IdEquipmentNavigation)
                .Include(x => x.IdBrigadeNavigation)
                .Include(x => x.IdMaintenanceNavigation)
                .Where(x => !x.IsDelete
                    && x.Status != "выполнено"
                    && x.Status != "отменено"
                    && (x.Status == "просрочено" || x.PlannedDate < today));
            
            if(idWork != null)
            {
                query = query.Where(x => x.IdEquipmentNavigation.IdWork == idWork);
            }

            var list = query.Select(x => new
            {
                x.Id,
                x.PlannedDate,
                OverdueDays = today.DayNumber - x.PlannedDate.DayNumber,
                x.Status,
                Equipment = new
                {
                    x.IdEquipmentNavigation.Id,
                    x.IdEquipmentNavigation.InventoryNumber,
                    x.IdEquipmentNavigation.Title
                },
                MaintenanceType = x.IdMaintenanceNavigation,
                Brigade = x.IdBrigadeNavigation != null ? x.IdBrigadeNavigation.Title : "не назначена"
            }).ToList();

            return Ok(new
            {
                success = true,
                data = list,
                message = "Получены все просроченные ТО"
            });
        }

        [HttpPost("addSchedule")]
        public ActionResult<MaintenanceSchedule> AddSchedule(MaintenanceSchedule newSch)
        {
            bool exEq =_context.Equipments.Any(x => x.Id == newSch.IdEquipment);
            bool exBr = newSch.IdBrigade == null || _context.Brigades.Any(x => x.Id == newSch.IdBrigade);
            bool exMain =_context.MaintenanceTypes.Any(x => x.Id == newSch.IdMaintenance);
            if (!exEq || !exBr || !exMain)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование, рабочая бригада или вид ТО не найден",
                    error_code = "NOT_FOUND"
                });
            }

            if(newSch.PlannedDate <= DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Плановое ТО нельзя назначить на прошлую и текущую дату",
                    error_code = "BAD_REQUEST"
                });
            }
            // ('запланировано','назначено','выполняется','выполнено','отменено','просрочено')
            newSch.Status = "запланировано";
            newSch.IsDelete = false;
            _context.MaintenanceSchedules.Add(newSch);
            _context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                data = newSch,
                message = $"Плановое ТО зарегистрировано на дату {newSch.PlannedDate}"
            });
        }

        [HttpPost("{id}/create-order")]
        public ActionResult CreateOrderFromSchedule(int id, int userId)
        {
            var curSch = _context.MaintenanceSchedules
                .Include(x => x.IdEquipmentNavigation)
                .Include(x => x.IdMaintenanceNavigation)
                .FirstOrDefault(x => x.Id == id && !x.IsDelete);

            if (curSch == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Запись графика не найдена",
                    error_code = "NOT_FOUND"
                });
            }

            if(curSch.IdEquipmentNavigation.Status == "выведено из эксплуатации")
            {
                return Conflict(new
                {
                    success =false,
                    data = (object?)null,
                    message = "оборудование выведено из эксплуатации",
                    error_code = "CONFLICT"
                });
            }

            bool exOrder = _context.WorkOrders.Any(x => x.IdSchedules == id && x.Status != "отменена");
            if (exOrder)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "По данной записи графика запись уже есть",
                    error_code = "CONFLICT"
                });
            }

            bool exUser = _context.Users.Any(x => x.Id == userId);
            if (!exUser)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }

            int year = DateTime.Now.Year;
            int countInYear = _context.WorkOrders.Count(x => x.CreatedDate.Year == year) + 1;
            string orderNumber = $"Z-{year}-{countInYear:D4}";

            var plannedStart = curSch.PlannedDate.ToDateTime(new TimeOnly (8,0));
            var durationHours = (double)(curSch.IdMaintenanceNavigation.PlannedTime ?? 2);

            var newOrder = new WorkOrder
            {
                OrderNumber = orderNumber,
                Type = "плановая",
                Priority = "средний",
                Status = curSch.IdBrigade != null ? "назначена" : "создана",
                Description = $"Плановое ТО по графику: {curSch.IdMaintenanceNavigation.Title} ({curSch.IdEquipmentNavigation.Title})",
                CreatedDate = DateTime.Now,
                PlannedStartDate = plannedStart,
                PlannedEndDate = plannedStart.AddHours(durationHours),
                IdEquipment = curSch.IdEquipment,
                IdMaintenance = curSch.IdMaintenance,
                IdSchedules = curSch.Id,
                IdBrigade = curSch.IdBrigade,
                IdUser = userId
            };

            _context.WorkOrders.Add(newOrder);

            curSch.Status = "назначено";
            _context.SaveChanges();

            return StatusCode(StatusCodes.Status201Created, new
            {
                success = true,
                data = newOrder,
                message = "Заявка создана из графика ТО"
            });
        }

        [HttpPut("editSchedule")]
        public ActionResult<MaintenanceSchedule> EditSch(MaintenanceSchedule editSch)
        {
            var curSch = _context.MaintenanceSchedules.FirstOrDefault(x=> x.Id == editSch.Id);
            if(curSch == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Не найдено запланированного ТО",
                    error_code = "NOT_FOUND"
                });
            }
            bool exEq =_context.Equipments.Any(x => x.Id == editSch.IdEquipment);
            bool exBr = editSch.IdBrigade == null || _context.Brigades.Any(x => x.Id == editSch.IdBrigade);
            bool exMain =_context.MaintenanceTypes.Any(x => x.Id == editSch.IdMaintenance);
            if (!exEq || !exBr || !exMain)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование, рабочая бригада или вид ТО не найден",
                    error_code = "NOT_FOUND"
                });
            }

            if(editSch.PlannedDate <= DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Плановое ТО нельзя назначить на прошлую и текущую дату",
                    error_code = "BAD_REQUEST"
                });
            }
            // ('запланировано','назначено','выполняется','выполнено','отменено','просрочено')
            string[] statuses = {"запланировано", "назначено", "выполняется", "выполнено", "отменено", "просрочено"};
            bool curStatus = statuses.Any(x => x == editSch.Status);
            if (!curStatus)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Введен не верный статус",
                    error_code = "BAD_REQUEST"
                });
            }

            curSch.IdEquipment = editSch.IdEquipment;
            curSch.IdMaintenance = editSch.IdMaintenance;
            curSch.PlannedDate = editSch.PlannedDate;
            curSch.IdBrigade = editSch.IdBrigade;
            curSch.Status = editSch.Status;

            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = editSch,
                message = $"Информация о запланированном ТО обновлена"
            });
        }

        [HttpDelete("deleteSchedule")]
        public ActionResult<MaintenanceSchedule> DeleteSch(int id, string? reason)
        {
            var curSch = _context.MaintenanceSchedules.FirstOrDefault(x=> x.Id == id);
            if(curSch == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Не найдено запланированного ТО",
                    error_code = "NOT_FOUND"
                });
            }
            if (string.IsNullOrWhiteSpace(reason))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Необходимо указать причину удаления записи из графика ТО",
                    error_code = "VALIDATE_ERROR"
                });
            }
            if(curSch.Status == "выполняется")
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Нельзя удалить плановое ТО, когда оно выполняется",
                    error_code = "BAD_REQUEST"
                });
            }

            curSch.IsDelete = true;
            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = curSch,
                message = $"Информация о запланированном ТО обновлена"
            });
        }
    }
}
