using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class RevealRequest
{
    public int Id { get; set; }

    public int RecuriterId { get; set; }

    public int SeekerId { get; set; }

    public string? RequestedData { get; set; }

    public bool? Accept { get; set; }

    public string? AcceptedData { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int? JobId { get; set; }

    public virtual Job? Job { get; set; }

    public virtual User Recuriter { get; set; } = null!;

    public virtual User Seeker { get; set; } = null!;
}
