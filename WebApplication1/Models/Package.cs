using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Package
{
    public int Id { get; set; }

    public string NameEn { get; set; } = null!;

    public decimal DefaultPrice { get; set; }

    public int Duration { get; set; }

    public string? DescriptionEn { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? DescriptionAr { get; set; }

    public string? Image { get; set; }

    public string NameAr { get; set; } = null!;

    public int? FreeTrial { get; set; }

    public int? CountryId { get; set; }

    public bool IsHighlighted { get; set; }

    public int? Type { get; set; }

    public int UserType { get; set; }

    public virtual Country? Country { get; set; }

    public virtual ICollection<PackageLog> PackageLogs { get; set; } = new List<PackageLog>();

    public virtual ICollection<PackagePrice> PackagePrices { get; set; } = new List<PackagePrice>();

    public virtual ICollection<PackageSpecification> PackageSpecifications { get; set; } = new List<PackageSpecification>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
