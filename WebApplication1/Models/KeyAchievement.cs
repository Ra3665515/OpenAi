using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class KeyAchievement
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int IncrementId { get; set; }

    public int FrequencyId { get; set; }

    public int KpiId { get; set; }

    public int UnitId { get; set; }

    public decimal UnitValue { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Kpi Kpi { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
