using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class TransactionLog
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public string EntityType { get; set; } = null!;

    public int IdEntity { get; set; }

    public string ActionType { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedDate { get; set; }

    [ValidateNever]
    public virtual User IdUserNavigation { get; set; } = null!;
}
