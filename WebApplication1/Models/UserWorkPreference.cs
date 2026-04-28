using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserWorkPreference
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? WorkTypeId { get; set; }

    public int? JobTitleId { get; set; }

    public double? MinTargetSalary { get; set; }

    public double? MaxTargetSalary { get; set; }

    public string? CurrencySalary { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsActive { get; set; }

    public virtual JobTitle? JobTitle { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<WorkLocation> WorkLocations { get; set; } = new List<WorkLocation>();
}
