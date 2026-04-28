using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobTitle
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

    public int? JobCategoryId { get; set; }

    public bool Status { get; set; }

    public virtual JobCategory? JobCategory { get; set; }

    public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobSeekerInfo> JobSeekerInfos { get; set; } = new List<JobSeekerInfo>();

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    public virtual ICollection<UserExperience> UserExperiences { get; set; } = new List<UserExperience>();

    public virtual ICollection<UserWorkPreferenceJobTitle> UserWorkPreferenceJobTitles { get; set; } = new List<UserWorkPreferenceJobTitle>();

    public virtual ICollection<UserWorkPreference> UserWorkPreferences { get; set; } = new List<UserWorkPreference>();
}
