using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class ErrorLog
{
    public int Id { get; set; }

    public int? Platform { get; set; }

    public string? Ipaddress { get; set; }

    public string? Message { get; set; }

    public string? MessageTemplate { get; set; }

    public string? Level { get; set; }

    public DateTime TimeStamp { get; set; }

    public string? Exception { get; set; }

    public string? Properties { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Action { get; set; }

    public string? Body { get; set; }

    public int? UserId { get; set; }

    public bool IsSolved { get; set; }
}
