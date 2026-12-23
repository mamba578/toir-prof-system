using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class Material
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal StockQuantity { get; set; }

    public decimal MinQuantity { get; set; }

    public string StorageLocation { get; set; } = null!;

    public decimal? Price { get; set; }

    public string? Supplier { get; set; }

    [ValidateNever]
    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();
}
