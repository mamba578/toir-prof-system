using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class User
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Post { get; set; }

    public DateTime? RegisterDate { get; set; }

    public int IdRole { get; set; }

    public string? Password { get; set; }

    public int? IdWork { get; set; }

    public int? IdBrigade { get; set; }

    public bool IsActive { get; set; }

    [ValidateNever]
    public virtual ICollection<Equipment> EquipmentCreatedByNavigations { get; set; } = new List<Equipment>();

    [ValidateNever]
    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    [ValidateNever]
    public virtual ICollection<Equipment> EquipmentUpdateByNavigations { get; set; } = new List<Equipment>();

    [ValidateNever]
    public virtual Brigade? IdBrigadeNavigation { get; set; }

    [ValidateNever]
    public virtual Role IdRoleNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Workshop? IdWorkNavigation { get; set; }

    [ValidateNever]
    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();

    [ValidateNever]
    public virtual ICollection<OrderStatusLog> OrderStatusLogs { get; set; } = new List<OrderStatusLog>();

    [ValidateNever]
    public virtual ICollection<TransactionLog> TransactionLogs { get; set; } = new List<TransactionLog>();

    [ValidateNever]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
