using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class MediaNews
{
    public int Id { get; set; }

    public string? TitleAr { get; set; }

    public string? TitleEn { get; set; }

    public string? DescriptionAr { get; set; }

    public string? DescriptionEn { get; set; }

    public int DisplayOrder { get; set; }

    public string? CoverImage { get; set; }

    public string? ThumbnailImage { get; set; }

    public bool IsMain { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }
}
