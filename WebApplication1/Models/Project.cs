using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Project
{
    public int Id { get; set; }

    public string? ProjectName { get; set; }

    public double ProjectBudget { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? ProjectDescription { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public string? ProjectUrl { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? StartDate { get; set; }

    public int? CurrencyCountryId { get; set; }

    public string? ProjectMethodologyApplied { get; set; }

    public bool? CurrentlyWorkHere { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Country? CurrencyCountry { get; set; }

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
}
