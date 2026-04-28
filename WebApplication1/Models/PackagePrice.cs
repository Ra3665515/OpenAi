using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PackagePrice
{
    public int Id { get; set; }

    public int PackageId { get; set; }

    public int CountryId { get; set; }

    public decimal Price { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Country Country { get; set; } = null!;

    public virtual Package Package { get; set; } = null!;
}
