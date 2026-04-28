using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Faqquestion
{
    public int Id { get; set; }

    public string? QuestionEn { get; set; }

    public string? QuestionAr { get; set; }

    public string? AnswerEn { get; set; }

    public string? AnswerAr { get; set; }

    public int Order { get; set; }

    public int FaqgroupingId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Faqgrouping Faqgrouping { get; set; } = null!;
}
