using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Notification
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public bool IsRead { get; set; }

    public string? TitleAr { get; set; }

    public string? BodyAr { get; set; }

    public string? TitleEn { get; set; }

    public string? BodyEn { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? PhoneType { get; set; }

    public int? NotifyKey { get; set; }

    public int? RelatedId { get; set; }

    public int? SenderId { get; set; }

    public string? SubTitleAr { get; set; }

    public string? SubTitleEn { get; set; }

    public int? BodyType { get; set; }

    public int? JobId { get; set; }

    public virtual Job? Job { get; set; }

    public virtual ICollection<JobsAlertNotification> JobsAlertNotifications { get; set; } = new List<JobsAlertNotification>();

    public virtual User? Sender { get; set; }

    public virtual User? User { get; set; }
}
