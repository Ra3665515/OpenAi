using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Major
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool? IsMain { get; set; }

    public int? Type { get; set; }

    public virtual ICollection<AreaOfExpertise> AreaOfExpertises { get; set; } = new List<AreaOfExpertise>();

    public virtual ICollection<Kpi> Kpis { get; set; } = new List<Kpi>();

    public virtual ICollection<UserDiploma> UserDiplomas { get; set; } = new List<UserDiploma>();

    public virtual ICollection<UserEducation> UserEducations { get; set; } = new List<UserEducation>();
}
