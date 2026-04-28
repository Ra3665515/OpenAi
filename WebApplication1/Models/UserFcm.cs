using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserFcm
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DeviceType { get; set; }

    public string Fcm { get; set; } = null!;

    public int LangId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? MacAddress { get; set; }

    public virtual User User { get; set; } = null!;
}
