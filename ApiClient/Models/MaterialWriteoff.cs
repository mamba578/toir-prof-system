using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class MaterialWriteoff
{
    public int Id { get; set; }

    public int IdOrder { get; set; }

    public int IdMaterial { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public int IdUser { get; set; }

    public DateTime WriteoffDate { get; set; }

    [ValidateNever]
    public virtual Material IdMaterialNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual WorkOrder IdOrderNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual User IdUserNavigation { get; set; } = null!;
}
