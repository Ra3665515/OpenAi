using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PaymentAgency
{
    public int Id { get; set; }

    public string? AgencyNameEn { get; set; }

    public string? AgencyNameAr { get; set; }

    public string? AgencyLogo { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int Type { get; set; }

    public bool IsDefault { get; set; }

    public virtual ICollection<CountryPaymentAgency> CountryPaymentAgencies { get; set; } = new List<CountryPaymentAgency>();
}
