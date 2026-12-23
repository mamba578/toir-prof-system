using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ApiClient.Models;

public partial class Workshop
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    [ValidateNever]
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    [ValidateNever]
    public virtual ICollection<User> Users { get; set; } = new List<User>();

    [ValidateNever]
    public virtual ICollection<WorkBrigade> WorkBrigades { get; set; } = new List<WorkBrigade>();
}
