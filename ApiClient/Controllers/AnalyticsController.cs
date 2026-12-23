using System.IO.Compression;
using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        // 1)  Общий дашборд
        [HttpGet("dashboard")]
        public ActionResult GetDashboard(int? idWork = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var eqQuery = _context.Equipments.Where(x => !x.IsDelete).AsQueryable();
            var ordQuery = _context.WorkOrders.Include(x=>x.IdEquipmentNavigation).AsQueryable();
            var schQuery = _context.MaintenanceSchedules.Include(x=> x.IdEquipmentNavigation).Where(x => !x.IsDelete).AsQueryable();

            if(idWork != null)
            {
                eqQuery = eqQuery.Where(x=>x.IdWork == idWork);
                ordQuery = ordQuery.Where(x=>x.IdEquipmentNavigation.IdWork == idWork);
                schQuery = schQuery.Where(x=>x.IdEquipmentNavigation.IdWork == idWork);
            }

            if(startDate != null)
            {
                ordQuery = ordQuery.Where(x=>x.CreatedDate >= startDate);
                schQuery = schQuery.Where(x=>x.PlannedDate >= DateOnly.FromDateTime(startDate.Value));
            }

            if (endDate != null)
            {
                ordQuery = ordQuery.Where(x=>x.CreatedDate <= endDate);
                schQuery = schQuery.Where(x=>x.PlannedDate <= DateOnly.FromDateTime(endDate.Value));
            }

            var orders = ordQuery.ToList();
            var schedules = schQuery.ToList();

            int totalEquipment = eqQuery.Count();
            int inRepair = eqQuery.Count(x => x.Status == "в ремонте");

            int activeOrders = orders.Count(x => x.Status == "создана" || x.Status == "назначена" || x.Status == "в работе" || x.Status == "ожидает материалов");
            int completedOrders = orders.Count(x => x.Status == "выполнена" || x.Status == "закрыта");
            int overdueOrders = orders.Count(x => x.PlannedEndDate != null && x.PlannedEndDate < DateTime.Now && x.Status != "выполнена" && x.Status != "закрыта" && x.Status != "отменена");

            decimal totalDowntime = orders.Sum(x => x.Downtime ?? 0);
            decimal avgRepairTime = orders.Where(x => x.Downtime != null).Select(x => x.Downtime!.Value).DefaultIfEmpty(0).Average();

            int totalSchedules = schedules.Count;
            int doneSchedules= schedules.Count(x => x.Status == "выполнено");
            double schedulePercent = totalSchedules > 0 ? Math.Round((double)doneSchedules / totalSchedules * 100, 1) : 0;

            return Ok(new
            {
                success = true,
                data = new
                {
                    totalEquipment,
                    inRepair,
                    activeOrders,
                    completedOrders,
                    overdueOrders,
                    totalDowntime = Math.Round(totalDowntime, 2),
                    avgRepairTime = Math.Round(avgRepairTime, 2),
                    schedulePercent
                },
                message = "Данные дашборда получены"
            });
        }

        // 2) Сводка по заявкам
        [HttpGet("orders-summary")]
        public ActionResult GetOrdersSummary(int? idWork = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.WorkOrders.Include(x => x.IdEquipmentNavigation).AsQueryable();

            if(idWork != null) q = q.Where(x=>x.IdEquipmentNavigation.IdWork == idWork);
            if(startDate != null) q = q.Where(x=>x.CreatedDate >= startDate);
            if(endDate != null) q = q.Where(x=> x.CreatedDate <= endDate);

            var list = q.ToList();

            var byStatus = list.GroupBy(x => x.Status)
                .Select(g => new {status = g.Key, count = g.Count() })
                .ToList();

            var byType = list.GroupBy(x => x.Type)
                .Select(g => new {type = g.Key, count = g.Count()})
                .ToList();

            var byPriority = list.GroupBy(x => x.Priority)
                .Select(g => new{priority = g.Key, count = g.Count()})
                .ToList();

            return Ok(new
            {
                success = true,
                data = new {byStatus, byType, byPriority},
                message = "Сводка по заявкам получена"
            });
        }

        // 3) Простои оборудования
        [HttpGet("downtime")]
        public ActionResult GetDowntime(int? idWork = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.WorkOrders
                .Include(x=>x.IdEquipmentNavigation)
                .Where(x=>x.Downtime != null && x.Downtime > 0)
                .AsQueryable();

            if(idWork != null) q = q.Where(x => x.IdEquipmentNavigation.IdWork == idWork);
            if(startDate != null) q = q.Where(x => x.FactStartDate >= startDate);
            if(endDate != null) q = q.Where(x => x.FactEndDate <= endDate);

            var list = q.ToList();

            var topEquipment = list
                .GroupBy(x => new { x.IdEquipment, x.IdEquipmentNavigation.Title, x.IdEquipmentNavigation.InventoryNumber})
                .Select(x => new
                {
                    x.Key.IdEquipment,
                    x.Key.Title,
                    x.Key.InventoryNumber,
                    hours = Math.Round(x.Sum(g=>g.Downtime ?? 0), 2)
                })
                .OrderByDescending(x=>x.hours)
                .Take(10)
                .ToList();

            var byDays = list
                .Where(x=>x.FactEndDate != null)
                .GroupBy(x => x.FactEndDate!.Value.Date)
                .OrderBy(x => x.Key)
                .Select(x => new
                {
                    date = x.Key.ToString("yyyy-MM-dd"),
                    hours = Math.Round(x.Sum(w => w.Downtime ?? 0), 2)
                })
                .ToList();

            return Ok(new
            {
                success = true,
                data = new {topEquipment, byDays},
                message = "Аналитика простоев получена"
            });
        }

        // 4) Расход материалов
        [HttpGet("materials-analytics")]
        public ActionResult GetMaterialsAnalytics(int? idWork = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.MaterialWriteoffs
                .Include(x => x.IdMaterialNavigation)
                .Include(x => x.IdOrderNavigation)
                    .ThenInclude(x => x.IdEquipmentNavigation)
                .AsQueryable();

            if(idWork != null) q = q.Where(x=>x.IdOrderNavigation.IdEquipmentNavigation.IdWork == idWork);
            if(startDate != null) q = q.Where(x=>x.WriteoffDate >= startDate);
            if(endDate != null) q = q.Where(x => x.WriteoffDate <= endDate);

            var list = q.ToList();

            var topMaterials = list
                .GroupBy(x => new {x.IdMaterial, x.IdMaterialNavigation.Title, x.IdMaterialNavigation.Article})
                .Select(x => new
                {
                    x.Key.IdMaterial,
                    x.Key.Title,
                    x.Key.Article,
                    totalQuantity = x.Sum(c => c.Quantity),
                    totalCost = Math.Round(x.Sum(s => s.Quantity * s.Price), 2)
                })
                .OrderByDescending(x=>x.totalCost)
                .Take(10)
                .ToList();

            decimal grandTotal = Math.Round(list.Sum(x => x.Quantity * x.Price), 2);

            return Ok(new
            {
                success = true,
                data = new { grandTotal, topMaterials },
                message = "Аналитика по материалам получена"
            });
        }

        // 5) Эффективность бригад
        [HttpGet("brigades-efficiency")]
        public ActionResult GetBrigadesEfficiency(DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.WorkOrders
                .Include(x => x.IdBrigadeNavigation)
                .Where(x => x.IdBrigade != null)
                .AsQueryable();

            if(startDate != null) q = q.Where(x => x.CreatedDate >= startDate);
            if(endDate != null) q = q.Where(x => x.CreatedDate <= endDate);

            var list = q.ToList();

            var result = list
                .GroupBy(x=> new { x.IdBrigade, x.IdBrigadeNavigation!.Title })
                .Select( x => new
                {
                    x.Key.IdBrigade,
                    x.Key.Title,
                    totalOrders = x.Count(),
                    completedOrder = x.Count(s => s.Status == "выполнена" || s.Status == "закрыта"),
                    overdueOrders = x.Count(c => c.PlannedEndDate != null && c.PlannedEndDate < DateTime.Now && c.Status != "выполнена" && c.Status != "закрыта" && c.Status != "отменена"),
                    avgHours = Math.Round(x.Where(z => z.Downtime != null).Select(z=>z.Downtime!.Value).DefaultIfEmpty(0).Average(), 2)
                })
                .OrderByDescending(x => x.completedOrder)
                .ToList();

            return Ok(new
            {
                success = true,
                data = result,
                message = "Рейтинг эффективности бригад получен"
            });
        }

        // 6) Выполнение графика ТО
        [HttpGet("schedule-compliance")]
        public ActionResult GetScheduleCompliance(int? idWork = null, DateOnly? startDate = null, DateOnly? endDate = null)
        {
            var q = _context.MaintenanceSchedules
                .Include(x=>x.IdEquipmentNavigation)
                .Where(x=>!x.IsDelete)
                .AsQueryable();
            
            if(idWork != null) q = q.Where(x=>x.IdEquipmentNavigation.IdWork == idWork);
            if(startDate != null) q = q.Where(x=>x.PlannedDate >= startDate);
            if(endDate != null) q = q.Where(x => x.PlannedDate <= endDate);

            var list = q.ToList();
            var today = DateOnly.FromDateTime(DateTime.Now);

            int planned = list.Count;
            int completed = list.Count(x => x.Status == "выполнено");
            int overdue = list.Count(x => x.Status != "выполнено" && x.Status != "отменено" && (x.Status == "просрочено" || x.PlannedDate < today));
            double percent = planned > 0 ? Math.Round((double)completed / planned * 100, 1) : 0;

            return Ok(new
            {
                success = true,
                data = new { planned, completed, overdue, percent },
                message = "Показатели выполнения графика ТО получены"
            });
        }
    }
}
