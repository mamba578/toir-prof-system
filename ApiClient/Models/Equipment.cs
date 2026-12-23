using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class Equipment
{
    public int Id { get; set; }

    public string InventoryNumber { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string? SerialNumber { get; set; }

    public DateOnly CommissionDate { get; set; }

    public DateOnly OperationStartDate { get; set; }

    public DateOnly? DecommissionDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Manufacturer { get; set; }

    public DateOnly? WarrantyPeriod { get; set; }

    public string? PassportUrl { get; set; }

    public int IdWork { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateBy { get; set; }

    public bool IsDelete { get; set; }

    [ValidateNever]
    public virtual User? CreatedByNavigation { get; set; }

    [ValidateNever]
    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    [ValidateNever]
    public virtual Workshop IdWorkNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    [ValidateNever]
    public virtual User? UpdateByNavigation { get; set; }

    [ValidateNever]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
