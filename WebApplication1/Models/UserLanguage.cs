using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class UserLanguage
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int LanguageId { get; set; }

    public int ScoreId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsFromCv { get; set; }

    public virtual Language Language { get; set; } = null!;

    public virtual Score Score { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
