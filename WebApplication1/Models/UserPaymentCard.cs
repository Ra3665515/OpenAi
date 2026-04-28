using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserPaymentCard
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Number { get; set; }

    public string? Holder { get; set; }

    public string? ExpiryMonth { get; set; }

    public string? ExpiryYear { get; set; }

    public string? RegistrationId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Brand { get; set; }

    public DateTime? LastUsedDate { get; set; }

    public bool IsDefault { get; set; }

    public string? InitialTransactionId { get; set; }

    public string? RecurringPaymentAgreement { get; set; }

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual User User { get; set; } = null!;
}
