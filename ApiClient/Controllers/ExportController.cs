using ApiClient.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public ExportController(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // Метод для сборки PDF файла
        private static byte[] MakePdf(string title, List<string> lines)
        {
            return Document.Create(container =>
            {
                
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header()
                        .PaddingBottom(10)
                        .Text(title)
                        .FontSize(16)
                        .Bold();

                    page.Content()
                        .Column(col =>
                        {
                            col.Spacing(4);
                            foreach(var line in lines)
                            {
                                col.Item().Text(line);
                            }
                        });

                    page.Footer()
                        .AlignRight()
                        .Text($"Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(9);
                    
                });
            }).GeneratePdf();
        }

        // 1) PDF: Карточка оборудования
        [HttpGet("equipment/{id}/pdf")]
        public ActionResult ExportEquipmentPdf(int id)
        {
            var curEq = _context.Equipments
                .Include(x=>x.IdWorkNavigation)
                .Include(x=>x.WorkOrders)
                .FirstOrDefault(x=>x.Id == id);
            
            if(curEq == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование не найдено",
                    error_code = "NOT_FOUND"
                });
            }

            var lines = new List<string>
            {
                $"Инвентарный номер: {curEq.InventoryNumber}",
                $"Наименование: {curEq.Title}",
                $"Модель: {curEq.Model}",
                $"Цех: {curEq.IdWorkNavigation?.Title ?? "-"}",
                $"Статус: {curEq.Status}",
                $"Дата ввода в эксплуатацию: {curEq.CommissionDate}",
                $"Всего заявок по оборудованию: {curEq.WorkOrders.Count}",
                " ",
                "Последние заявки:"
            };

            foreach(var o in curEq.WorkOrders.OrderByDescending(x => x.CreatedDate).Take(10))
            {
                lines.Add($"- {o.OrderNumber} | {o.Type} | {o.Status} | {o.CreatedDate:dd.MM.yyyy}");
            }

            byte[] pdf = MakePdf($"Карточка оборудования: {curEq.Title}", lines);
            return File(pdf, "application/pdf", $"equipment_{curEq.Id}.pdf");
        }

        // 2) PDF: Детальная информация о заявке
        [HttpGet("work-orders/{id}/pdf")]
        public ActionResult ExportOrderPdf(int id)
        {
            var curOrder = _context.WorkOrders
                .Include(x=>x.IdEquipmentNavigation)
                .Include(x=>x.IdBrigadeNavigation)
                .Include(x=>x.MaterialWriteoffs)
                    .ThenInclude(x=>x.IdMaterialNavigation)
                .FirstOrDefault(x=>x.Id == id);
            
            if(curOrder == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Заявка не найдена",
                    error_code = "NOT_FOUND"
                });
            }

            var lines = new List<string>
            {
                $"Номер заявки: {curOrder.OrderNumber}",
                $"Тип: {curOrder.Type} | Приоретет: {curOrder.Priority} | Статус: {curOrder.Status}",
                $"Оборудование: {curOrder.IdEquipmentNavigation?.Title} ({curOrder.IdEquipmentNavigation?.InventoryNumber})",
                $"Бригада: {curOrder.IdBrigadeNavigation?.Title ?? "Не назначена"}",
                $"Дата создания: {curOrder.CreatedDate: dd.MM.yyyy HH:mm}",
                $"Факт. начало: {(curOrder.FactStartDate.HasValue ? curOrder.FactStartDate.Value.ToString("dd.MM.yyyy HH:mm") : "-")}",
                $"Факт. окончание: {(curOrder.FactEndDate.HasValue ? curOrder.FactEndDate.Value.ToString("dd.MM.yyyy HH:mm") : "-")}",
                $"Простой (часов): {curOrder.Downtime ?? 0}",
                $"Описание: {curOrder.Description}",
                $"Отчет: {curOrder.Report}",
                " ",
                "Списанные материал:"
            };
            
            if(!curOrder.MaterialWriteoffs.Any())
            {
                lines.Add("- Материалы не списывались");
            }
            foreach(var m in curOrder.MaterialWriteoffs)
            {
                lines.Add($"- {m.IdMaterialNavigation?.Title}: {m.Quantity} шт. x {m.Price} руб. = {m.Quantity * m.Price: F2} руб");
            }
            byte[] pdf = MakePdf($"Заявка № {curOrder.OrderNumber}", lines);
            return File(pdf, "application/pdf", $"order_{curOrder.OrderNumber}.pdf");
        }

        // 3) PDF: Отчет по цеху зза период
        [HttpGet("workshops/{idWork}/pdf")]
        public ActionResult ExoprtWorkshopPdf(int idWork, DateTime? startDate = null, DateTime? endDate = null)
        {
            var workshop = _context.Workshops.FirstOrDefault(x=>x.Id == idWork);

            if(workshop == null)
            {
                return NotFound(new
                {
                    success = false,
                    data  = (object?)null,
                    message = "Цех не найден",
                    error_code = "NOT_FOUND"
                });
            }

            var q = _context.WorkOrders
                .Include(x=>x.IdEquipmentNavigation)
                .Where(x=>x.IdEquipmentNavigation.IdWork == idWork)
                .AsQueryable();

            if(startDate != null) q = q.Where(x=>x.CreatedDate >= startDate);
            if(endDate != null) q = q.Where(x=>x.CreatedDate <= endDate);

            var orders = q.ToList();
            decimal totalDowntime = orders.Sum(x=>x.Downtime ?? 0);

            var lines = new List<string>
            {
                $"Цех: {workshop.Title}",
                $"Период: {(startDate?.ToString("dd.MM.yyyy") ?? "начало")} - {(endDate?.ToString("dd.MM.yyyy") ?? "сейчас")}",
                $"Всего заявок: {orders.Count}",
                $"Выполнено / закрыто: {orders.Count(o=>o.Status == "выполнена" || o.Status == "закрыта")}",
                $"Суммарный простой(часов): {totalDowntime:F2}",
                " ",
                "Список заявок:"
            };

            foreach(var o in orders.OrderByDescending(x => x.CreatedDate).Take(30))
            {
                lines.Add($"- {o.OrderNumber} | {o.IdEquipmentNavigation?.Title} | {o.Status} | {o.Downtime ?? 0} ч.");
            }

            byte[] pdf = MakePdf($"Отчет по цеху: {workshop.Title}", lines);
            return File(pdf, "application/pdf", $"workshop_{idWork}.pdf");
        }

        // 4) PDF: отчет по материалам
        [HttpGet("materials/pdf")]
        public ActionResult ExportMaterialPdf(int? idWork = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.MaterialWriteoffs
                .Include(x=>x.IdMaterialNavigation)
                .Include(x=>x.IdOrderNavigation)
                    .ThenInclude(x=>x.IdEquipmentNavigation)
                .AsQueryable();

            if(idWork != null) q = q.Where(x=>x.IdOrderNavigation.IdEquipmentNavigation.IdWork == idWork);
            if(startDate != null) q = q.Where(x=>x.WriteoffDate >= startDate);
            if(endDate != null) q = q.Where(x=>x.WriteoffDate <= endDate);

            var list = q.ToList();
            var grouped = list
                .GroupBy(x => new { x.IdMaterial, Title = x.IdMaterialNavigation?.Title ?? "Без названия"})
                .Select(x => new
                {
                    x.Key.Title,
                    Qty = x.Sum(c=>c.Quantity),
                    Cost = x.Sum(s => s.Quantity * s.Price)
                })
                .OrderByDescending(x=>x.Cost)
                .ToList();

            var lines = new List<string>
            {
                $"Период: {(startDate?.ToString("dd.MM.yyyy") ?? "начало")} - {(endDate?.ToString("dd.MM.yyyy") ?? "сейчас")}",
                $"Всего списаний: {list.Count}",
                $"Общая сумма списаний: {grouped.Sum(x=>x.Cost):F2} руб.",
                " ",
                "Расход по позициям:"
            };

            foreach(var g in grouped)
            {
                lines.Add($"- {g.Title} - {g.Qty} ед. - {g.Cost:F2} руб.");
            }

            byte[] pdf = MakePdf("Отчет по расходу материалов", lines);
            return File(pdf, "application/pdf", $"materials_report.pdf");
        }

        // 5) PDF: отчет по эффективности бригад
        [HttpGet("brigades/pdf")]
        public ActionResult ExportBrigadePdf(DateTime? startDate = null, DateTime? endDate = null)
        {
            var q = _context.WorkOrders
                .Include(x => x.IdBrigadeNavigation)
                .Where(x => x.IdBrigade != null)
                .AsQueryable();

            if(startDate!= null) q = q.Where(x=>x.CreatedDate >= startDate);
            if(endDate != null) q = q.Where(x=>x.CreatedDate <= endDate);

            var list = q.ToList();
            var grouped = list
                .GroupBy(x=>x.IdBrigadeNavigation!.Title)
                .Select(x => new
                {
                    Title = x.Key,
                    Total = x.Count(),
                    Done = x.Count(c => c.Status == "выполнена" || c.Status == "закрыта"),
                    AvgHours = x.Where(w => w.Downtime != null).Select(s => s.Downtime!.Value).DefaultIfEmpty(0).Average()
                })
                .OrderByDescending(x=>x.Done)
                .ToList();

            var lines = new List<string>
            {
                $"Период: {(startDate?.ToString("dd.MM.yyyy") ?? "начало")} - {(endDate?.ToString("dd.MM.yyyy") ?? "сейчас")}",
                $"Всего бригад в отчете: {grouped.Count}",
                " ",
                "Показатель эффективности:" 
            };

            foreach(var b in grouped)
            {
                lines.Add($"- {b.Title} | Всего заявок: {b.Total} | Всего выполнено: {b.Done} | Среднее время: {b.AvgHours:F2} ч.");
            }

            byte[] pdf = MakePdf("Отчет по эффективности бригад", lines);
            return File(pdf, "application/pdf", "brigades_report.pdf");
        }

        // 6) Создание временной ссылки на 15 секунд
        [HttpPost("share-link")]
        public ActionResult CreatShareLink(
            string reportType,
            int? entityId = null,
            int? idWork = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        )
        {
            byte[] pdfBytes;
            string fileName;
            switch (reportType.ToLower())
            {
                case "equipment":
                    var eqRes = ExportEquipmentPdf(entityId ?? 0) as FileContentResult;
                    if(eqRes == null) return NotFound(new {success = false, data = (object?)null, message = "Оборудование не найдено", error_code = "NOT_FOUND"});
                    pdfBytes = eqRes.FileContents;
                    fileName = eqRes.FileDownloadName;
                    break;

                case "order":
                    var ordRes = ExportOrderPdf(entityId ?? 0) as FileContentResult;
                    if(ordRes == null) return NotFound(new{success = false, data = (object?)null, message = "Заявка не найлена", error_code = "NOT_FOUND"});
                    pdfBytes = ordRes.FileContents;
                    fileName = ordRes.FileDownloadName;
                    break;

                case "workshop":
                    var wRes = ExoprtWorkshopPdf(idWork ?? 0, startDate, endDate) as FileContentResult;
                    if(wRes == null) return NotFound(new {success = false, data = (object?)null, message = "Цех не найден", error_code = "NOT_FOUND"});
                    pdfBytes = wRes.FileContents;
                    fileName = wRes.FileDownloadName;
                    break;

                case "materials":
                    var mRes = (FileContentResult)ExportMaterialPdf(idWork, startDate, endDate);
                    pdfBytes = mRes.FileContents;
                    fileName = mRes.FileDownloadName;
                    break;
                
                case "brigades":
                    var bRes = (FileContentResult)ExportBrigadePdf(startDate, endDate);
                    pdfBytes = bRes.FileContents;
                    fileName = bRes.FileDownloadName;
                    break;

                default:
                    return BadRequest(new
                    {
                        success = false,
                        data = (object?)null,
                        message = "Неизвестный тип отчёта. Доступно: equipment, order, workshop, materials, brigades",
                        error_code = "BAD_REQUEST"
                    });
            }

            string token = Guid.NewGuid().ToString("N");
            DateTime expiresAt = DateTime.UtcNow.AddSeconds(15);

            _cache.Set(token, (pdfBytes, fileName), TimeSpan.FromSeconds(15));

            string url = $"{Request.Scheme}://{Request.Host}/api/Export/download/{token}";

            return Ok(new{
                success = true,
                data = new {token, url, expiresInSeconds = 15, expiresAt},
                message = "Временная ссылка создана"
            });
        }

        // 7) Скачивание файла по временной ссылке, без JWT-токена
        [AllowAnonymous]
        [HttpGet("downland/{token}")]
        public ActionResult DownloadByToken(string token)
        {
            if(!_cache.TryGetValue(token, out(byte[] Bytes, string FileName) file))
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Ссылка недействительна или ее срок действия истек",
                    error_code = "NOT_FOUND"
                });
            }
            
            return File(file.Bytes, "application/pdf", file.FileName);
        }
    }
}
