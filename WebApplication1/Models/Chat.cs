using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Chat
{
    public int Id { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public string? Message { get; set; }

    public bool? IsRead { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? MessageType { get; set; }

    public int? JobId { get; set; }

    public bool? IsReceiverDeleted { get; set; }

    public bool? IsSenderDeleted { get; set; }

    public int? InterviewId { get; set; }

    public int? JobOfferId { get; set; }

    public virtual Interview? Interview { get; set; }

    public virtual Job? Job { get; set; }

    public virtual User Receiver { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
