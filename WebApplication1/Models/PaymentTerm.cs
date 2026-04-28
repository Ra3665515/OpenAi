using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PaymentTerm
{
    public int Id { get; set; }

    public string? TermNameEn { get; set; }

    public string? TermNameAr { get; set; }

    public int NoOfMonths { get; set; }

    public double SeekerDiscount { get; set; }

    public double RecuiterDiscount { get; set; }

    public bool IsEnabledForSeeker { get; set; }

    public bool IsEnabledForRecuiter { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
