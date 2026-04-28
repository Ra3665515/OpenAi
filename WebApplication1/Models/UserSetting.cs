using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserSetting
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int AppSettingId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool Status { get; set; }

    public virtual AppSetting AppSetting { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
