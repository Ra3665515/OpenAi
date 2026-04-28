using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserExperience
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int JobTitleId { get; set; }

    public int CityId { get; set; }

    public DateTime StartDate { get; set; }

    public bool? CurrentlyWorkHere { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Description { get; set; }

    public string? ManagerName { get; set; }

    public string? ManagerJobTitle { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int AgencyId { get; set; }

    public bool? HideMyCompanyName { get; set; }

    public int? WorkTypeId { get; set; }

    public int? IndustryId { get; set; }

    public int? JobLevelId { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public double? AnnualRevenue { get; set; }

    public int? CurrencyCountryId { get; set; }

    public int? NumOfEmployeeManaged { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Agency Agency { get; set; } = null!;

    public virtual City City { get; set; } = null!;

    public virtual Country? CurrencyCountry { get; set; }

    public virtual Industry? Industry { get; set; }

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
