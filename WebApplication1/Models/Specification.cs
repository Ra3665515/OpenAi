using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Specification
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public string? Description { get; set; }

    public int Type { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int Feature { get; set; }

    public string? ArDescription { get; set; }

    public int UserType { get; set; }

    public virtual ICollection<PackageSpecification> PackageSpecifications { get; set; } = new List<PackageSpecification>();

    public virtual ICollection<SubscriptionSpecification> SubscriptionSpecifications { get; set; } = new List<SubscriptionSpecification>();
}
