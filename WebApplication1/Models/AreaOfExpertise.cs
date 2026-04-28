using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class AreaOfExpertise
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int MajorId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? ExperienceYearId { get; set; }

    public bool IsFromCv { get; set; }

    public virtual ExperienceYear? ExperienceYear { get; set; }

    public virtual Major Major { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
