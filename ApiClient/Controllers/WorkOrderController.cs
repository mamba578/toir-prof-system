using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ObjectPool;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkOrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkOrderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public ActionResult AllOrders(string? status = null, 
                                        string? priority = null, 
                                        string? type = null, 
                                        int? idEq = null,
                                        int? idBr = null,
                                        int? idWork = null,
                                        int? idUser = null,
                                        DateTime? createDate = null,
                                        DateTime? endDate = null)
        {
            var orders = _context.WorkOrders.Include(x=>x.IdEquipmentNavigation).AsEnumerable();
            if(status != null) orders = orders.Where(x => x.Status == status);
            if(priority != null) orders = orders.Where(x => x.Priority == priority);
            if(type != null) orders = orders.Where(x => x.Type == type);
            if(idEq != null) orders = orders.Where(x => x.IdEquipment == idEq);
            if(idBr != null) orders = orders.Where(x => x.IdBrigade == idBr);
            if(idWork != null) orders = orders.Where(x => x.IdEquipmentNavigation.IdWork == idWork);
            if(idUser != null) orders = orders.Where(x => x.IdUser == idUser);
            if(createDate != null) orders = orders.Where(x => x.CreatedDate == createDate);
            if(endDate != null) orders = orders.Where(x => x.FactEndDate == endDate);

            return Ok(new
            {
                success = true,
                data = orders,
                message = "Получен список заявок на ТО"
            });
        }

        [HttpGet("{id}")]
        public ActionResult ById(int id)
        {
            var curOrder = _context.WorkOrders
                .Include(x => x.OrderStatusLogs)
                .Include(x => x.MaterialWriteoffs)
                .Include(x => x.IdEquipmentNavigation)
                .Include(x => x.IdBrigadeNavigation)
                .FirstOrDefault(x => x.Id == id);
            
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

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Получена информация о заявке"
            });
        }

        [HttpPost("create")]
        public ActionResult CreateOrder(WorkOrder newOrder)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string curRole = User.FindFirstValue(ClaimTypes.Role)!;
            int.TryParse(User.FindFirstValue("work_id"), out int userWorkId);

            if(newOrder.Type == "аварийная" && string.IsNullOrWhiteSpace(newOrder.Reason))
            {
                return BadRequest(new
                {
                    success =  false,
                    data = (object?)null,
                    message = "Для аварийной заявки необходимо указать причину",
                    error_code = "BAD_REQUEST"
                });
            }

            var curEq = _context.Equipments.FirstOrDefault(x => x.Id == newOrder.IdEquipment && !x.IsDelete);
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

            if(curEq.Status == "выведно из эксплуатации")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Нельзя создать заявку на списаное оборудование",
                    error_code = "CONFLICT"
                });
            }

            if(curRole == "мастер цеха" && curEq.IdWork != userWorkId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    data = (object?) null,
                    message = "Мастер может создавать заявки только для своего цеха",
                    error_code = "FORBIDDEN"
                });
            }

            int countOrders = _context.WorkOrders.Count(x => x.CreatedDate.Year == DateTime.Now.Year) + 1;
            
            newOrder.OrderNumber = $"Z-{DateTime.Now.Year}-{countOrders:4D}";
            newOrder.Status = "создана";
            newOrder.CreatedDate = DateTime.Now;
            newOrder.IdUser = userId;
            newOrder.IdBrigade = null;
            newOrder.FactStartDate = null;
            newOrder.FactEndDate = null;
            newOrder.Downtime = null;
            newOrder.Report = null;

            _context.WorkOrders.Add(newOrder);
            _context.SaveChanges();

            _context.OrderStatusLogs.Add(new OrderStatusLog
            {
                IdOrder = newOrder.Id,
                OldStatus = null,
                NewStatus = "создана",
                ChangedDate = DateTime.Now,
                IdUser = userId,
                Comment = "Заявка создана"
            });
            _context.SaveChanges();

            return StatusCode(StatusCodes.Status201Created,new
            {
                success = true,
                data = newOrder,
                message = "заявка создана"
            });
        }

        [HttpPut("editOrder")]
        public ActionResult EditOrder(WorkOrder editOrder)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string curRole = User.FindFirstValue(ClaimTypes.Role)!;

            var curOrder = _context.WorkOrders.FirstOrDefault(x => x.Id == editOrder.Id);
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

            if(curOrder.IdUser != userId && curRole != "мастер цеха" && curRole != "администратор")
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    success = false,
                    data = (object?)null,
                    message = "Редактирование доступно только создателю заявки или мастеру цеха",
                    error_code = "FORBIDDEN"
                });
            }

            if(editOrder.PlannedStartDate != null && editOrder.PlannedEndDate != null && editOrder.PlannedStartDate > editOrder.PlannedEndDate)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Плановая дата начала не может быть позже даты окончания",
                    error_code = "BAD_REQUEST"
                });
            }

            curOrder.Priority = editOrder.Priority;
            curOrder.Description = editOrder.Description;
            curOrder.Reason = editOrder.Reason;
            curOrder.PlannedEndDate = editOrder.PlannedEndDate;
            curOrder.PlannedStartDate = editOrder.PlannedStartDate;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Информация о заявке обновлена"
            });
        }

        [HttpDelete("deleteOrder")]
        public ActionResult DeleteOrder(int id)
        {
            var curOrder = _context.WorkOrders.FirstOrDefault(x => x.Id == id);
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

            if (curOrder.Status != "создана")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Удаление разрешено только для заявок в статусе «создана»",
                    error_code = "CONFLICT"
                });
            }

            var logs = _context.OrderStatusLogs.Where(x => x.IdOrder == id);
            _context.OrderStatusLogs.RemoveRange(logs);
            _context.WorkOrders.Remove(curOrder);
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Заявка удалена"
            });
        }

        [HttpPost("assignOrder")]
        public ActionResult AssignOrder(int id, int idBr, DateTime planStart, DateTime planEnd)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var curOrder = _context.WorkOrders.FirstOrDefault(x => x.Id == id);
            if(curOrder == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Бригада не найдена",
                    error_code = "NOT_FOUND"
                });
            }

            bool exBr = _context.WorkBrigades.Any(x => x.Id == idBr);
            if (!exBr)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Рабочая бригада не найдена",
                    error_code = "NOT_FOUND"
                });
            }

            if(planStart > planEnd)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Плановая дата окончания должна быть позже даты начала",
                    error_code = "BAD_REQUEST"
                });
            }
            
            bool isBusy = _context.WorkOrders.Any(x =>
                x.Id != id &&
                x.IdBrigade == idBr &&
                (x.Status == "назначена" || x.Status =="в работе") &&
                x.PlannedStartDate < planEnd &&
                x.PlannedEndDate > planStart);

            if (isBusy)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Выбранная рабочая бригада уже занята на другой заявке в это время",
                    error_code = "CONFLICT"
                });
            } 

            _context.OrderStatusLogs.Add(new OrderStatusLog
            {
                IdOrder = curOrder.Id,
                OldStatus = curOrder.Status,
                NewStatus = "назначена",
                ChangedDate = DateTime.Now,
                IdUser = userId,
                Comment = "Назначена бригада"
            });

            curOrder.IdBrigade = idBr;
            curOrder.PlannedStartDate = planStart;
            curOrder.PlannedEndDate = planEnd;
            curOrder.Status = "назначена";

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Бригада назначена на заявку"
            });
        }

        [HttpPost("startOrder")]
        public ActionResult StartOrder(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var curOrder = _context.WorkOrders
                .Include(x => x.IdEquipmentNavigation)
                .FirstOrDefault(x=>x.Id==id);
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

            if(curOrder.Status != "назначена")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Начать работу можно только по назначенное заявке",
                    error_code = "CONFLICT"
                });
            }

            _context.OrderStatusLogs.Add(new OrderStatusLog
            {
                IdOrder = curOrder.Id,
                OldStatus = curOrder.Status,
                NewStatus = "в работе",
                ChangedDate = DateTime.Now,
                IdUser = userId,
                Comment = "Работы начаты"
            });

            curOrder.Status = "в работе";
            curOrder.FactStartDate = DateTime.Now;
            curOrder.IdEquipmentNavigation.Status = "в ремонте";

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Заявка переведена в работу"
            });
        }

        [HttpPost("completeOrder")]
        public ActionResult CompleteOrder(int id, string report, [FromBody] List<MaterialWriteoff>? materials)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var curOrder = _context.WorkOrders.FirstOrDefault(x=>x.Id == id);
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

            if(curOrder.Status != "в работе")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Завершить можно только заявку в статусе \"в работе\"",
                    error_code = "CONFLICT"
                });
            }

            if (string.IsNullOrWhiteSpace(report))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Необходимо указать отчет о выполненных работах",
                    error_code = "BAD_REQUEST"
                });
            }

            if(materials != null)
            {
                foreach(var item in materials)
                {
                    var curMat = _context.Materials.FirstOrDefault(x => x.Id == item.IdMaterial);
                    if(curMat == null)
                    {
                        return NotFound(new
                        {
                            success = false,
                            data = (object?)null,
                            message = "Материал не найден",
                            error_code = "NOT_FOUND"
                        });
                    }

                    if(curMat.StockQuantity < item.Quantity)
                    {
                        return Conflict(new
                        {
                            success = false,
                            data = (object?)null,
                            message = "Недостаточно материала на складе",
                            error_code = "CONFLICT"
                        });
                    }

                    curMat.StockQuantity -= item.Quantity;

                    item.IdOrder = curOrder.Id;
                    item.Price = (decimal)curMat.Price;
                    item.WriteoffDate = DateTime.Now;
                    _context.MaterialWriteoffs.Add(item);
                }
            }

            curOrder.FactEndDate = DateTime.Now;
            if(curOrder.FactStartDate != null)
            {
                curOrder.Downtime = Math.Round((decimal)(curOrder.FactEndDate.Value - curOrder.FactStartDate.Value).TotalHours, 2);
            }

            _context.OrderStatusLogs.Add(new OrderStatusLog
            {
                IdOrder = curOrder.Id,
                OldStatus = "в работе",
                NewStatus = "выполнена",
                ChangedDate = DateTime.Now,
                IdUser = userId,
                Comment = "Работы выполнены"
            });

            curOrder.Report = report;
            curOrder.Status = "выполнена";

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Заявка выполнена и отправлена на проверку мастеру"
            });
        }

        [HttpPost("closeOrder")]
        public ActionResult CloseOrder(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var curOrder = _context.WorkOrders
                    .Include(x=>x.IdEquipmentNavigation)
                    .Include(x=>x.IdSchedulesNavigation)
                    .FirstOrDefault(x => x.Id == id);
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

            if(curOrder.Status != "выполнена")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Закрыть можно только заявку в статусе выполнена",
                    error_code = "CONFLICT"
                });
            }

            _context.OrderStatusLogs.Add(new OrderStatusLog
            {
                IdOrder = curOrder.Id,
                OldStatus = "выполнена",
                NewStatus = "закрыта",
                ChangedDate = DateTime.Now,
                IdUser = userId,
                Comment = "Работа проверена и принята мастером"
            });

            curOrder.Status = "закрыта";
            curOrder.IdEquipmentNavigation.Status = "в работе";

            if (curOrder.IdSchedulesNavigation != null)
            {
                curOrder.IdSchedulesNavigation.Status = "выполнено";
            }

            _context.SaveChanges();
            return Ok(new
            {
                success = true,
                data = curOrder,
                message = "Заявка проверена и закрыта"
            });
        }
    }
}
