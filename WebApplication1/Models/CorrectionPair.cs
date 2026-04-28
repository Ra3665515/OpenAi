using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class CorrectionPair
{
    public int Id { get; set; }

    public string? InCorrectedNameEn { get; set; }

    public string? InCorrectedNameAr { get; set; }

    public string? CorrectedNameEn { get; set; }

    public string? CorrectedNameAr { get; set; }

    public int? RelatedId { get; set; }

    public int Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int Type { get; set; }
}
