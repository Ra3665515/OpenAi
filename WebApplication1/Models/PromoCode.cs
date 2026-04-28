using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PromoCode
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public decimal DiscountAmount { get; set; }

    public bool IsPercentage { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public long UsesCount { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public long UsedCount { get; set; }

    public bool IsExpired { get; set; }

    public int UserType { get; set; }

    public virtual ICollection<PromoCodeLog> PromoCodeLogs { get; set; } = new List<PromoCodeLog>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
