using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OrgInfo
{
    public int Id { get; set; }

    public int? SizeId { get; set; }

    public string? BackupEmail { get; set; }

    public string? AccountHandelerName { get; set; }

    public string? AccountHandelerEmail { get; set; }

    public string? AccountHandelerPhone { get; set; }

    public double? AnnualRevenue { get; set; }

    public string? Website { get; set; }

    public int OrganizationId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? CurrencyCountryId { get; set; }

    public virtual Country? CurrencyCountry { get; set; }

    public virtual User Organization { get; set; } = null!;

    public virtual Size? Size { get; set; }
}
