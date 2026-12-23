using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class Brigade
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public bool IsMobile { get; set; }

    [ValidateNever]
    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    [ValidateNever]
    public virtual ICollection<User> Users { get; set; } = new List<User>();

    [ValidateNever]
    public virtual ICollection<WorkBrigade> WorkBrigades { get; set; } = new List<WorkBrigade>();
    
    [ValidateNever]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
