using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class JobsAlertNotification
{
    public int Id { get; set; }

    public int AlertId { get; set; }

    public int JobId { get; set; }

    public int? NotificationId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool? IsChecked { get; set; }

    public virtual Alert Alert { get; set; } = null!;

    public virtual Job Job { get; set; } = null!;

    public virtual Notification? Notification { get; set; }
}
