using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Alert
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Model { get; set; }

    public int Type { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Title { get; set; }

    public bool? StopAlert { get; set; }

    public int? JobId { get; set; }

    public int? OrganizationId { get; set; }

    public int? JobsCount { get; set; }

    public virtual ICollection<JobsAlertNotification> JobsAlertNotifications { get; set; } = new List<JobsAlertNotification>();

    public virtual User User { get; set; } = null!;
}
