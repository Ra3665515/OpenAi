using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OrgWebSite
{
    public int Id { get; set; }

    public string? WebsiteUrl { get; set; }

    public int OrganizationId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual User Organization { get; set; } = null!;
}
