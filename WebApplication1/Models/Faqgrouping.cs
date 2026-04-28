using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Faqgrouping
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public int Order { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int UserTypeId { get; set; }

    public virtual ICollection<Faqquestion> Faqquestions { get; set; } = new List<Faqquestion>();
}
