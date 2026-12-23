using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class StandartTime
{
    public int Id { get; set; }

    public string Model { get; set; } = null!;

    public int IdMaintenance { get; set; }

    public int MinHour { get; set; }

    public int MaxHour { get; set; }

    [ValidateNever]
    public virtual MaintenanceType IdMaintenanceNavigation { get; set; } = null!;
}
