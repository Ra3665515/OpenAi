using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobOffer
{
    public int Id { get; set; }

    public DateTime JoiningDate { get; set; }

    public DateTime ResponseTime { get; set; }

    public int? JobTitleId { get; set; }

    public double Salary { get; set; }

    public string? Description { get; set; }

    public int? JobId { get; set; }

    public int JobSeekerId { get; set; }

    public int OrganizationId { get; set; }

    public int Status { get; set; }

    public int? UserId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Title { get; set; }

    public int? JobCategoryId { get; set; }

    public string? DraftTitle { get; set; }

    public int? CurrencyCountryId { get; set; }

    public virtual Country? CurrencyCountry { get; set; }

    public virtual Job? Job { get; set; }

    public virtual JobCategory? JobCategory { get; set; }

    public virtual ICollection<JobOfferReason> JobOfferReasons { get; set; } = new List<JobOfferReason>();

    public virtual User JobSeeker { get; set; } = null!;

    public virtual JobTitle? JobTitle { get; set; }

    public virtual User Organization { get; set; } = null!;

    public virtual User? User { get; set; }

    public virtual ICollection<Benefit> Benefits { get; set; } = new List<Benefit>();
}
