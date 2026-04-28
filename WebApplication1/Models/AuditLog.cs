using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class AuditLog
{
    public int Id { get; set; }

    public string? TableName { get; set; }

    public string? ColumnName { get; set; }

    public string? AliasColumnName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public int RecordId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }
}
