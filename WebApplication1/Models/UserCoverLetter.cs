using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserCoverLetter
{
    public int Id { get; set; }

    public int? JobId { get; set; }

    public int UserId { get; set; }

    public string? JobTitle { get; set; }

    public string? CompanyName { get; set; }

    public string? FirstName { get; set; }

    public string? Email { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public string? ExecutionDate { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? CompanyLocation { get; set; }

    public string? UserLocation { get; set; }

    public virtual Job? Job { get; set; }

    public virtual User User { get; set; } = null!;
}
