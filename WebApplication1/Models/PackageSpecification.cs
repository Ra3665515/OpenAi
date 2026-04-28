using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class PackageSpecification
{
    public int Id { get; set; }

    public int PackageId { get; set; }

    public int SpecificationId { get; set; }

    public int? Count { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsAvailable { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsUnlimited { get; set; }

    public virtual Package Package { get; set; } = null!;

    public virtual Specification Specification { get; set; } = null!;
}
