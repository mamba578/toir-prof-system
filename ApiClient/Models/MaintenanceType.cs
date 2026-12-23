using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class MaintenanceType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? IntervalType { get; set; }

    public int? IntervalValue { get; set; }

    public int? PlannedTime { get; set; }

    public bool? NeedStop { get; set; }

    public bool? IsActive { get; set; }

    [ValidateNever]
    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    [ValidateNever]
    public virtual ICollection<StandartTime> StandartTimes { get; set; } = new List<StandartTime>();

    [ValidateNever]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
