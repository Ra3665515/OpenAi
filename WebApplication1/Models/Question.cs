using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Question
{
    public int Id { get; set; }

    public string? QuestionAr { get; set; }

    public string? QuestionEn { get; set; }

    public int AnswerType { get; set; }

    public bool? HasCompletion { get; set; }

    public int QuestionTypeId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? CompletionType { get; set; }

    public virtual ICollection<JobQuestion> JobQuestions { get; set; } = new List<JobQuestion>();

    public virtual QuestionType QuestionType { get; set; } = null!;
}
