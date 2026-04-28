using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Assessment
{
    public int Id { get; set; }

    public int InterviewId { get; set; }

    public int RecruiterId { get; set; }

    public int JobSeekerId { get; set; }

    public string? AssessorName { get; set; }

    public string? Description { get; set; }

    public int AssessorRate { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? UserId { get; set; }

    public virtual Interview Interview { get; set; } = null!;

    public virtual User? User { get; set; }
}
