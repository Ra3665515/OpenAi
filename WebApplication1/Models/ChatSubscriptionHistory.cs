using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class ChatSubscriptionHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RecruiterId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? PackageId { get; set; }

    public virtual User User { get; set; } = null!;
}
