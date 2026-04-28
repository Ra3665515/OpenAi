using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserDiploma
{
    public int Id { get; set; }

    public int DiplomaId { get; set; }

    public int? MajorId { get; set; }

    public DateTime DiplomaCompletionDate { get; set; }

    public int AgencyId { get; set; }

    public int? IndustryId { get; set; }

    public int? CountryId { get; set; }

    public int? CityId { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int UserId { get; set; }

    public virtual Agency Agency { get; set; } = null!;

    public virtual City? City { get; set; }

    public virtual Country? Country { get; set; }

    public virtual Diploma Diploma { get; set; } = null!;

    public virtual Industry? Industry { get; set; }

    public virtual Major? Major { get; set; }

    public virtual User User { get; set; } = null!;
}
