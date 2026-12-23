using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class WorkOrder
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? Reason { get; set; }

    public int IdEquipment { get; set; }

    public int? IdSchedules { get; set; }

    public int IdMaintenance { get; set; }

    public int IdUser { get; set; }

    public int? IdBrigade { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? PlannedStartDate { get; set; }

    public DateTime? PlannedEndDate { get; set; }

    public DateTime? FactStartDate { get; set; }

    public DateTime? FactEndDate { get; set; }

    public string? Report { get; set; }

    public decimal? Downtime { get; set; }

    [ValidateNever]
    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    [ValidateNever]
    public virtual Brigade? IdBrigadeNavigation { get; set; }

    [ValidateNever]
    public virtual Equipment IdEquipmentNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual MaintenanceType IdMaintenanceNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual MaintenanceSchedule? IdSchedulesNavigation { get; set; }

    [ValidateNever]
    public virtual User IdUserNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();
    
    [ValidateNever]
    public virtual ICollection<OrderStatusLog> OrderStatusLogs { get; set; } = new List<OrderStatusLog>();
}
