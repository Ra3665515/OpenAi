using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class AppSetting
{
    public int Id { get; set; }

    public string? Group { get; set; }

    public string? Key { get; set; }

    public string? ValueEn { get; set; }

    public string? EndPoint { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? ParentId { get; set; }

    public string? ValueAr { get; set; }

    public int? Type { get; set; }

    public int? SettingType { get; set; }

    public string? Image { get; set; }

    public string? TitleAr { get; set; }

    public string? TitleEn { get; set; }

    public virtual ICollection<AppSetting> InverseParent { get; set; } = new List<AppSetting>();

    public virtual AppSetting? Parent { get; set; }

    public virtual ICollection<UserSetting> UserSettings { get; set; } = new List<UserSetting>();
}
