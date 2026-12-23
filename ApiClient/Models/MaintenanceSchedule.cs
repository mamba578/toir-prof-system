using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class MaintenanceSchedule
{
    public int Id { get; set; }

    public int IdEquipment { get; set; }

    public int IdMaintenance { get; set; }

    public DateOnly PlannedDate { get; set; }

    public int? IdBrigade { get; set; }

    public string Status { get; set; } = null!;

    public bool IsDelete { get; set; }

    [ValidateNever]
    public virtual Brigade? IdBrigadeNavigation { get; set; }

    [ValidateNever]
    public virtual Equipment IdEquipmentNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual MaintenanceType IdMaintenanceNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
