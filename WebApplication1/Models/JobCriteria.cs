using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobCriteria
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public int Type { get; set; }

    public int? RelatedId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? FromValue { get; set; }

    public int? ToValue { get; set; }

    public int? AnotherRelatedId { get; set; }

    public virtual Job Job { get; set; } = null!;
}
