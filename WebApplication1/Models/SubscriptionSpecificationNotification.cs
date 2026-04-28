using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class SubscriptionSpecificationNotification
{
    public long Id { get; set; }

    public long SubscriptionSpecificationId { get; set; }

    public int Percent { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual SubscriptionSpecification SubscriptionSpecification { get; set; } = null!;
}
