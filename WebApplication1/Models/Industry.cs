using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Industry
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

    public string? Image { get; set; }

    public int? UserCareerInterestId { get; set; }

    public virtual UserCareerInterest? UserCareerInterest { get; set; }

    public virtual ICollection<UserCertification> UserCertifications { get; set; } = new List<UserCertification>();

    public virtual ICollection<UserDiploma> UserDiplomas { get; set; } = new List<UserDiploma>();

    public virtual ICollection<UserExperience> UserExperiences { get; set; } = new List<UserExperience>();

    public virtual ICollection<UserIndustry> UserIndustries { get; set; } = new List<UserIndustry>();

    public virtual ICollection<UserTrainingCourse> UserTrainingCourses { get; set; } = new List<UserTrainingCourse>();
}
