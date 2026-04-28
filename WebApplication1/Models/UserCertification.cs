using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserCertification
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? CertificationId { get; set; }

    public int AgencyId { get; set; }

    public string? CertificationNo { get; set; }

    public DateTime IssueDate { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public int? IndustryId { get; set; }

    public string? CertificationProfession { get; set; }

    public string? CertificationLink { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool Expired { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public int CityId { get; set; }

    public string? Duration { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Agency Agency { get; set; } = null!;

    public virtual Certification? Certification { get; set; }

    public virtual Industry? Industry { get; set; }

    public virtual User User { get; set; } = null!;
}
