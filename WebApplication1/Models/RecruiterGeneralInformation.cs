using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class RecruiterGeneralInformation
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public int? HrJobTitleId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int CountryId { get; set; }

    public int UserId { get; set; }

    public string? JobTitleName { get; set; }

    public virtual Country Country { get; set; } = null!;

    public virtual HrJobTitle? HrJobTitle { get; set; }

    public virtual User User { get; set; } = null!;
}
