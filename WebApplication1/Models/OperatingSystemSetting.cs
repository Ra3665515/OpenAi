using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OperatingSystemSetting
{
    public int Id { get; set; }

    public string? OperatingSystem { get; set; }

    public bool Force { get; set; }

    public string? Version { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }
}
