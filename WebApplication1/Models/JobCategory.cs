using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobCategory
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

    public string? Icon { get; set; }

    public string? Image { get; set; }

    public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobTitle> JobTitles { get; set; } = new List<JobTitle>();

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}
