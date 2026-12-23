using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class WorkBrigade
{
    public int Id { get; set; }

    public int IdWork { get; set; }

    public int IdBrigade { get; set; }

    [ValidateNever]
    public virtual Brigade IdBrigadeNavigation { get; set; } = null!;

    [ValidateNever]
    public virtual Workshop IdWorkNavigation { get; set; } = null!;
}
