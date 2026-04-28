using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class LoginHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? DeviceType { get; set; }

    public string? PlatformType { get; set; }

    public int AuthType { get; set; }

    public string? AuthData { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual User User { get; set; } = null!;
}
