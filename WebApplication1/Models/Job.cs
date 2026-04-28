using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Job
{
    public int Id { get; set; }

    public int OwnerId { get; set; }

    public int? JobCategoryId { get; set; }

    public int JobTitleId { get; set; }

    public int? WorkTypeId { get; set; }

    public int? CountryId { get; set; }

    public string? Description { get; set; }

    public bool HideCompany { get; set; }

    public int Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int CityId { get; set; }

    public int? ContractPeriodId { get; set; }

    public int? SkillId { get; set; }

    public int JobLevelId { get; set; }

    public string? Email { get; set; }

    public string? ShareLink { get; set; }

    public int? CurrencyCountryId { get; set; }

    public double? OfferedSalaryFrom { get; set; }

    public double? OfferedSalaryTo { get; set; }

    public DateTime? PublishDate { get; set; }

    public bool? BoostStatus { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int? MaxOverAllExperience { get; set; }

    public int? MinOverAllExperience { get; set; }

    public int? PackageId { get; set; }
    public string? JobEmbedding { get; set; }
    public int? AishortList { get; set; }

    public virtual ICollection<AishortListParsedUser> AishortListParsedUsers { get; set; } = new List<AishortListParsedUser>();

    public virtual ICollection<Chat> Chats { get; set; } = new List<Chat>();

    public virtual City City { get; set; } = null!;

    public virtual ExperienceYear? ContractPeriod { get; set; }

    public virtual Country? Country { get; set; }

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    public virtual ICollection<JobActiveHistory> JobActiveHistories { get; set; } = new List<JobActiveHistory>();

    public virtual ICollection<JobApplicant> JobApplicants { get; set; } = new List<JobApplicant>();

    public virtual JobCategory? JobCategory { get; set; }

    public virtual ICollection<JobCriteria> JobCriteria { get; set; } = new List<JobCriteria>();

    public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobQuestion> JobQuestions { get; set; } = new List<JobQuestion>();

    public virtual ICollection<JobReport> JobReports { get; set; } = new List<JobReport>();

    public virtual ICollection<JobSeekerStatus> JobSeekerStatuses { get; set; } = new List<JobSeekerStatus>();

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual ICollection<JobViewHistory> JobViewHistories { get; set; } = new List<JobViewHistory>();

    public virtual ICollection<JobsAlertNotification> JobsAlertNotifications { get; set; } = new List<JobsAlertNotification>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual User Owner { get; set; } = null!;

    public virtual ICollection<RevealRequest> RevealRequests { get; set; } = new List<RevealRequest>();

    public virtual Skill? Skill { get; set; }

    public virtual ICollection<UserCoverLetter> UserCoverLetters { get; set; } = new List<UserCoverLetter>();

    public virtual ICollection<Benefit> Benefits { get; set; } = new List<Benefit>();
}
