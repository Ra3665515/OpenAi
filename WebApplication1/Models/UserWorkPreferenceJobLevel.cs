using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserWorkPreferenceJobLevel
{
    public int Id { get; set; }

    public int JobLevelId { get; set; }

    public int UserWorkPreferenceId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsFromCv { get; set; }

    public virtual UserWorkPreference1 UserWorkPreference { get; set; } = null!;
}
