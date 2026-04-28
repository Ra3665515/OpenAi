using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobOfferReason
{
    public int Id { get; set; }

    public int JobOfferId { get; set; }

    public int ReasonId { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual JobOffer JobOffer { get; set; } = null!;

    public virtual Reason Reason { get; set; } = null!;
}
