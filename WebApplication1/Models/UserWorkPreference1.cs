using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserWorkPreference1
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public double? MinTargetSalary { get; set; }

    public double? MaxTargetSalary { get; set; }

    public int? CurrencyCountryId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public double? TargetSalary { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Country? CurrencyCountry { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserWorkPreferenceJobLevel> UserWorkPreferenceJobLevels { get; set; } = new List<UserWorkPreferenceJobLevel>();

    public virtual ICollection<UserWorkPreferenceJobTitle> UserWorkPreferenceJobTitles { get; set; } = new List<UserWorkPreferenceJobTitle>();

    public virtual ICollection<UserWorkPreferenceLocation> UserWorkPreferenceLocations { get; set; } = new List<UserWorkPreferenceLocation>();

    public virtual ICollection<UserWorkPreferenceWorkType> UserWorkPreferenceWorkTypes { get; set; } = new List<UserWorkPreferenceWorkType>();
}
