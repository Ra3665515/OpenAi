using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class OrgMissionVision
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Mission { get; set; }

    public string? MissionImg { get; set; }

    public string? Vision { get; set; }

    public string? VisionImg { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public virtual User User { get; set; } = null!;
}
