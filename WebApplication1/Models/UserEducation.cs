using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserEducation
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int QualificationLevelId { get; set; }

    public int MajorId { get; set; }

    public DateTime DegreeCompletionDate { get; set; }

    public int CityId { get; set; }

    public int AgencyId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public DateTime? DegreeStartDate { get; set; }

    public string? Description { get; set; }

    public bool CurrentStudyHere { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Agency Agency { get; set; } = null!;

    public virtual City City { get; set; } = null!;

    public virtual Major Major { get; set; } = null!;

    public virtual QualificationLevel QualificationLevel { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
