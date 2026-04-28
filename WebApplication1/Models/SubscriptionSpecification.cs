using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class SubscriptionSpecification
{
    public long Id { get; set; }

    public long SubscriptionId { get; set; }

    public int SpecificationId { get; set; }

    public int? LimitNumber { get; set; }

    public int? UsedNumber { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsAvailable { get; set; }

    public int? AdminLimitNumber { get; set; }

    public bool IsUnlimited { get; set; }

    public virtual Specification Specification { get; set; } = null!;

    public virtual Subscription Subscription { get; set; } = null!;

    public virtual ICollection<SubscriptionSpecificationNotification> SubscriptionSpecificationNotifications { get; set; } = new List<SubscriptionSpecificationNotification>();
}
