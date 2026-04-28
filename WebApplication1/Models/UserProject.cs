using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserProject
{
    public int Id { get; set; }

    public int JobSeekerId { get; set; }

    public int ProjectId { get; set; }

    public string? Role { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public bool IsFromCv { get; set; }

    public virtual User JobSeeker { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
