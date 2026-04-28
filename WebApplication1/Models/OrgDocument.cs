using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OrgDocument
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? CompanyLogo { get; set; }

    public string? NationalAddress { get; set; }

    public string? CommercialRegistration { get; set; }

    public string? ValueAddedCertificate { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsSubmitted { get; set; }

    public int? CountryId { get; set; }

    public int Status { get; set; }

    public virtual Country? Country { get; set; }

    public virtual User User { get; set; } = null!;
}
