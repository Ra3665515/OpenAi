using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class EmailLog
{
    public long Id { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? Otp { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CreatedOn { get; set; }
}
