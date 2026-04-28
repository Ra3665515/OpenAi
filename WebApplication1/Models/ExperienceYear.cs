using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class ExperienceYear
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public string? Code { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<AreaOfExpertise> AreaOfExpertises { get; set; } = new List<AreaOfExpertise>();

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
