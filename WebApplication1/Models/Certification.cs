using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Certification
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

    public bool? Status { get; set; }

    public string? UserEnteredName { get; set; }

    public virtual ICollection<UserCertification> UserCertifications { get; set; } = new List<UserCertification>();
}
