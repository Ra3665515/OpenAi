using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Interview
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string? Time { get; set; }

    public int InterviewMode { get; set; }

    public string? Location { get; set; }

    public string? Message { get; set; }

    public int Status { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool Draft { get; set; }

    public int? JobId { get; set; }

    public int? Rate { get; set; }

    public string? Title { get; set; }

    public int? OrganizationId { get; set; }

    public int? ReasonId { get; set; }

    public string? Description { get; set; }

    public int? JobTitleId { get; set; }

    public string? ToTime { get; set; }

    public string? CustomReason { get; set; }

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<Chat> Chats { get; set; } = new List<Chat>();

    public virtual Job? Job { get; set; }

    public virtual User? Organization { get; set; }

    public virtual Reason? Reason { get; set; }

    public virtual User User { get; set; } = null!;
}
