using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobQuestion
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public int? QuestionId { get; set; }

    public int? QuestionCompletionId { get; set; }

    public string? CustomQuestion { get; set; }

    public int? AnswerType { get; set; }

    public bool IsScreening { get; set; }

    public string? IdealAnswer { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual ICollection<JobQuestionAnswer> JobQuestionAnswers { get; set; } = new List<JobQuestionAnswer>();

    public virtual Question? Question { get; set; }
}
