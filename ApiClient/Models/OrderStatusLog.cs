using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class OrderStatusLog
{
    public int Id { get; set; }

    public int IdOrder { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public int IdUser { get; set; }

    public DateTime ChangedDate { get; set; }

    public string? Comment { get; set; }

    [ValidateNever]
    public virtual WorkOrder IdOrderNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual User IdUserNavigation { get; set; } = null!;
}
