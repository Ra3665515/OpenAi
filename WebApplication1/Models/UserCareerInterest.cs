using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserCareerInterest
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int CountryId { get; set; }

    public int IndustryId { get; set; }

    public virtual ICollection<Country> Countries { get; set; } = new List<Country>();

    public virtual ICollection<Industry> Industries { get; set; } = new List<Industry>();
}
