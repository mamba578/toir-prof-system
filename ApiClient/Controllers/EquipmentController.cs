using ApiClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EquipmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("AllEquipments")]
        public ActionResult<Equipment> All(int? filterWork, string? filterStatus, string? filterModel, string? search, bool? isDelete = null)
        {
            var equips = _context.Equipments.ToList();
            if(filterWork != null)
            {
                equips = equips.Where(e => e.IdWork == filterWork).ToList();
            }

            if(filterStatus != null)
            {
                equips = equips.Where(e => e.Status == filterStatus).ToList();
            }

            if(filterModel != null)
            {
                equips = equips.Where(e => e.Model == filterModel).ToList();
            }

            if(search != null)
            {
                equips = equips.Where(e => e.InventoryNumber.ToLower().Contains(search.ToLower()) || e.Title.ToLower().Contains(search.ToLower())).ToList();
            }

            if(isDelete != null)
            {
                equips = equips.Where(x=>x.IsDelete == isDelete).ToList();
            }

            return Ok(new
                {
                    success = true,
                    data = equips,
                    message = "Получены оборудования"
                });
        }

        [HttpGet("GetDetails")]
        public ActionResult<Equipment> GetDetails(int id)
        {
            var detailCard = _context.Equipments
                .Include(x => x.EquipmentStatusHistories)
                .Include(x => x.WorkOrders)
                .FirstOrDefault(x => x.Id == id);
            return detailCard == null ?
                    NotFound(new
                    {
                        success = false,
                        data = (object?)null,
                        message = "Оборудование не найдено",
                        error_code = "NOT_FOUND"
                    }) :
                    Ok(new
                    {
                        success = true,
                        data = detailCard,
                        message = "Детальная карточка товара получена"
                    });
        }

        [HttpPost("AddEquip")]
        public ActionResult<Equipment> AddEquip(Equipment newEq)
        {
            bool equipExist = _context.Equipments.Any(x => x.InventoryNumber == newEq.InventoryNumber);
            if (equipExist)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование с таким инвертарным номером уже есть",
                    error_code = "CONFLICT"
                });
            }

            if(newEq.CommissionDate > newEq.OperationStartDate)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Дата ввода в эксплуатацию не может быть позже даты ввода в работу",
                    error_code = "VALIDATE_ERROR"
                });
            }
            bool createrExist = newEq.CreatedBy == null || _context.Users.Any(x => x.Id == newEq.CreatedBy);
            bool updaterExist = _context.Users.Any(x => x.Id == newEq.UpdateBy);
            bool workExist = _context.Workshops.Any(x => x.Id == newEq.IdWork);

            if(!createrExist || (!updaterExist && newEq.UpdateBy!=null) || !workExist)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Пользователь или цех не найден",
                    error_code = "NOT_FOUND"
                });
            }

            newEq.Id = 0;
            newEq.Status = "в работе";
            newEq.UpdateDate = null;
            newEq.UpdateBy = null;
            newEq.IsDelete = false;
            
            _context.Equipments.Add(newEq);
            _context.SaveChanges();
            return StatusCode(StatusCodes.Status201Created ,new
            {
                success = true,
                data = newEq,
                message = "Новое оборудование создано"
            });
        }

        [HttpPut("UpdateEquip/{id}")]
        public ActionResult UpdateEquip(int id, Equipment updatedEq)
        {
            var existingEq = _context.Equipments.FirstOrDefault(x => x.Id == id && !x.IsDelete);
            if (existingEq == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование не найдено",
                    error_code = "NOT_FOUND"
                });
            }

            bool duplicateInv = _context.Equipments.Any(x => x.InventoryNumber == updatedEq.InventoryNumber && x.Id != id);
            if (duplicateInv)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование с таким инвентарным номером уже существует",
                    error_code = "CONFLICT"
                });
            }

            string[] allowedStatuses = { "в работе", "в ремонте", "в простое", "выведено из эксплуатации" };
            if (!allowedStatuses.Contains(updatedEq.Status))
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Недопустимый статус оборудования",
                    error_code = "VALIDATE_ERROR"
                });
            }

            if (existingEq.Status == "выведено из эксплуатации" && updatedEq.Status != "выведено из эксплуатации")
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Нельзя изменить статус оборудования, выведенного из эксплуатации",
                    error_code = "CONFLICT"
                });
            }

            if (updatedEq.CommissionDate > updatedEq.OperationStartDate)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Дата ввода в эксплуатацию не может быть позже даты ввода в работу",
                    error_code = "VALIDATE_ERROR"
                });
            }

            if (updatedEq.DecommissionDate != null && updatedEq.DecommissionDate <= updatedEq.CommissionDate)
            {
                return BadRequest(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Дата списания должна быть позже даты ввода в эксплуатацию",
                    error_code = "VALIDATE_ERROR"
                });
            }

            bool workExist = _context.Workshops.Any(x => x.Id == updatedEq.IdWork);
            bool updaterExist = updatedEq.UpdateBy == null || _context.Users.Any(x => x.Id == updatedEq.UpdateBy);
            if (!workExist || !updaterExist)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Указанный цех или пользователь не найден",
                    error_code = "NOT_FOUND"
                });
            }

            if (existingEq.Status != updatedEq.Status && updatedEq.UpdateBy != null)
            {
                _context.EquipmentStatusHistories.Add(new EquipmentStatusHistory
                {
                    IdEquipment = existingEq.Id,
                    OldStatus = existingEq.Status,
                    NewStatus = updatedEq.Status,
                    UpdateDate = DateTime.Now,
                    IdUser = updatedEq.UpdateBy.Value,
                    Reason = "Изменение статуса при редактировании карточки оборудования"
                });
            }

            existingEq.InventoryNumber = updatedEq.InventoryNumber;
            existingEq.Title = updatedEq.Title;
            existingEq.Model = updatedEq.Model;
            existingEq.SerialNumber = updatedEq.SerialNumber;
            existingEq.CommissionDate = updatedEq.CommissionDate;
            existingEq.OperationStartDate = updatedEq.OperationStartDate;
            existingEq.DecommissionDate = updatedEq.DecommissionDate;
            existingEq.Status = updatedEq.Status;
            existingEq.Manufacturer = updatedEq.Manufacturer;
            existingEq.WarrantyPeriod = updatedEq.WarrantyPeriod;
            existingEq.PassportUrl = updatedEq.PassportUrl;
            existingEq.IdWork = updatedEq.IdWork;
            existingEq.UpdateBy = updatedEq.UpdateBy;
            existingEq.UpdateDate = DateTime.Now;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = existingEq,
                message = "Данные оборудования успешно обновлены"
            });
        }

        [HttpDelete("DeleteEquip/{id}")]
        public ActionResult DeleteEquip(int id)
        {
            var existingEq = _context.Equipments.FirstOrDefault(x => x.Id == id && !x.IsDelete);
            if (existingEq == null)
            {
                return NotFound(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование не найдено",
                    error_code = "NOT_FOUND"
                });
            }

            bool hasOrders = _context.WorkOrders.Any(x => x.IdEquipment == id);
            if (hasOrders)
            {
                return Conflict(new
                {
                    success = false,
                    data = (object?)null,
                    message = "Оборудование нельзя удалить, так как у него есть связанные заявки",
                    error_code = "CONFLICT"
                });
            }

            existingEq.IsDelete = true;
            existingEq.UpdateDate = DateTime.Now;
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                data = (object?)null,
                message = "Оборудование успешно удалено"
            });
        }
    }
}
