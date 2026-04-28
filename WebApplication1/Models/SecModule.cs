using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class SecModule
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public string? ModuleNameAr { get; set; }

    public string? ModuleNameEn { get; set; }

    public int? ParentId { get; set; }

    public virtual ICollection<SecModule> InverseParent { get; set; } = new List<SecModule>();

    public virtual SecModule? Parent { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
