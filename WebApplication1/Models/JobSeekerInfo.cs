using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobSeekerInfo
{
    public int Id { get; set; }

    public int? WorkTypeId { get; set; }

    public int JobSeekerId { get; set; }

    public int? VisaStatusId { get; set; }

    public int? NationalityId { get; set; }

    public int? GenderId { get; set; }

    public DateTime? DateofBirth { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? JopPosition { get; set; }

    public int? MaritalStatusId { get; set; }

    public int? JobTitleId { get; set; }

    public bool IsParsedBefore { get; set; }

    public virtual User JobSeeker { get; set; } = null!;

    public virtual JobTitle? JobTitle { get; set; }

    public virtual Country? Nationality { get; set; }

    public virtual VisaStatus? VisaStatus { get; set; }
}
