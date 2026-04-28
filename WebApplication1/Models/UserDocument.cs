using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserDocument
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int Type { get; set; }

    public string? Document { get; set; }

    public string? Extension { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public bool IsDeleted { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public virtual User User { get; set; } = null!;
}
