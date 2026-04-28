using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class SocialLogin
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? AppId { get; set; }

    public string? Image { get; set; }

    public bool Enabled { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int Type { get; set; }
}
