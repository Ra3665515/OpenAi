using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PackageLog
{
    public int Id { get; set; }

    public int PackageId { get; set; }

    public string? FieldName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? Action { get; set; }

    public int GroupId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int ActionType { get; set; }

    public virtual Package Package { get; set; } = null!;
}
