using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Agency
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public int Type { get; set; }

    public string? Logo { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? CityId { get; set; }

    public int? OrganizationId { get; set; }

    public bool? Status { get; set; }

    public string? UserEnteredName { get; set; }

    public virtual City? City { get; set; }

    public virtual User? Organization { get; set; }

    public virtual ICollection<UserCertification> UserCertifications { get; set; } = new List<UserCertification>();

    public virtual ICollection<UserDiploma> UserDiplomas { get; set; } = new List<UserDiploma>();

    public virtual ICollection<UserEducation> UserEducations { get; set; } = new List<UserEducation>();

    public virtual ICollection<UserExperience> UserExperiences { get; set; } = new List<UserExperience>();

    public virtual ICollection<UserTrainingCourse> UserTrainingCourses { get; set; } = new List<UserTrainingCourse>();
}
