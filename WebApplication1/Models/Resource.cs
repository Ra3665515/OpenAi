using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Resource
{
    public int Id { get; set; }

    public string? Key { get; set; }

    public string? Value { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }
}
