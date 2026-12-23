using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class EquipmentStatusHistory
{
    public int Id { get; set; }

    public int IdEquipment { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public DateTime UpdateDate { get; set; }

    public int IdUser { get; set; }

    public int? IdOrder { get; set; }

    public string? Reason { get; set; }

    [ValidateNever]
    public virtual Equipment IdEquipmentNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual WorkOrder? IdOrderNavigation { get; set; }

    [ValidateNever]
    public virtual User IdUserNavigation { get; set; } = null!;
}
