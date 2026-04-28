using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserTrainingCourse
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CourseId { get; set; }

    public int? AgencyId { get; set; }

    public string? CertificationNo { get; set; }

    public DateTime IssueDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public int? IndustryId { get; set; }

    public int? TraningModeId { get; set; }

    public int? TrainingProfessionId { get; set; }

    public bool? Expired { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public bool? CurrentlyStudy { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Agency? Agency { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Industry? Industry { get; set; }

    public virtual TrainingProfession? TrainingProfession { get; set; }

    public virtual TraningMode? TraningMode { get; set; }

    public virtual User User { get; set; } = null!;
}
