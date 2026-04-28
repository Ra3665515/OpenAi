using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobReport
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public string? Reason { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int UserId { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
