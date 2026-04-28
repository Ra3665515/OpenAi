using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class CountryPaymentAgency
{
    public int Id { get; set; }

    public int CountryId { get; set; }

    public int PaymentAgencyId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsDefault { get; set; }

    public decimal Fees { get; set; }

    public virtual Country Country { get; set; } = null!;

    public virtual PaymentAgency PaymentAgency { get; set; } = null!;
}
