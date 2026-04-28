using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Phone { get; set; }

    public string? Password { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public int Type { get; set; }

    public string? UserName { get; set; }

    public int? CityId { get; set; }

    public int? ParentId { get; set; }

    public string? AvatarImg { get; set; }

    public string? Summary { get; set; }

    public bool? EmailVerified { get; set; }

    public bool? HideMyName { get; set; }

    public float CompletionPercent { get; set; }

    public bool? IsPublished { get; set; }

    public int? LoginCountryId { get; set; }

    public int? CountryId { get; set; }

    public bool? Deleted { get; set; }

    public bool? PhoneVerified { get; set; }

    public int? AuthType { get; set; }

    public int? CompletedProgress { get; set; }

    public int CompanyType { get; set; }

    public int ApproveStatus { get; set; }

    public bool? IsLogout { get; set; }

    public bool IsActive { get; set; }

    public string? HubSpotId { get; set; }

    public string? RecordHupSpotId { get; set; }

    public DateTime LastActivityOn { get; set; }

    public int RegisterType { get; set; }

    public DateTime? CompletionDate { get; set; }

    public DateTime? LastMonthlyCompletionDate { get; set; }

    public DateTime? ApplicationEncouragementDate { get; set; }

    public DateTime? JobAlertSetupPromptDate { get; set; }

    public DateTime LastUpdatedProfileOn { get; set; }

    public bool? HideMyCompanyName { get; set; }

    public DateTime? LastUpdatedProfileSentMail { get; set; }

    public bool IsStudent { get; set; }

    public string? BulkInsertKey { get; set; }

    public virtual Agency? Agency { get; set; }

    public virtual ICollection<AihistoryUsage> AihistoryUsages { get; set; } = new List<AihistoryUsage>();

    public virtual AiparsedUser? AiparsedUser { get; set; }

    public virtual ICollection<AishortListParsedUser> AishortListParsedUsers { get; set; } = new List<AishortListParsedUser>();

    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    public virtual ICollection<AreaOfExpertise> AreaOfExpertises { get; set; } = new List<AreaOfExpertise>();

    public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

    public virtual ICollection<Chat> ChatReceivers { get; set; } = new List<Chat>();

    public virtual ICollection<Chat> ChatSenders { get; set; } = new List<Chat>();

    public virtual ICollection<ChatSubscriptionHistory> ChatSubscriptionHistories { get; set; } = new List<ChatSubscriptionHistory>();

    public virtual City? City { get; set; }

    public virtual ICollection<Contact> Contacts { get; set; } = new List<Contact>();

    public virtual Country? Country { get; set; }

    public virtual ICollection<CvSubscriptionHistory> CvSubscriptionHistories { get; set; } = new List<CvSubscriptionHistory>();

    public virtual ICollection<Interview> InterviewOrganizations { get; set; } = new List<Interview>();

    public virtual ICollection<Interview> InterviewUsers { get; set; } = new List<Interview>();

    public virtual ICollection<User> InverseParent { get; set; } = new List<User>();

    public virtual ICollection<JobApplicant> JobApplicants { get; set; } = new List<JobApplicant>();

    public virtual ICollection<JobOffer> JobOfferJobSeekers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobOffer> JobOfferOrganizations { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobOffer> JobOfferUsers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobQuestionAnswer> JobQuestionAnswers { get; set; } = new List<JobQuestionAnswer>();

    public virtual ICollection<JobReport> JobReports { get; set; } = new List<JobReport>();

    public virtual JobSeekerInfo? JobSeekerInfo { get; set; }

    public virtual ICollection<JobSeekerStatus> JobSeekerStatusOrganizations { get; set; } = new List<JobSeekerStatus>();

    public virtual ICollection<JobSeekerStatus> JobSeekerStatusUsers { get; set; } = new List<JobSeekerStatus>();

    public virtual ICollection<JobViewHistory> JobViewHistories { get; set; } = new List<JobViewHistory>();

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    public virtual ICollection<KeyAchievement> KeyAchievements { get; set; } = new List<KeyAchievement>();

    public virtual Country? LoginCountry { get; set; }

    public virtual ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();

    public virtual ICollection<Notification> NotificationSenders { get; set; } = new List<Notification>();

    public virtual ICollection<Notification> NotificationUsers { get; set; } = new List<Notification>();

    public virtual OrgCultureBenefit? OrgCultureBenefit { get; set; }

    public virtual ICollection<OrgDocument> OrgDocuments { get; set; } = new List<OrgDocument>();

    public virtual OrgInfo? OrgInfo { get; set; }

    public virtual OrgMissionVision? OrgMissionVision { get; set; }

    public virtual ICollection<OrgWebSite> OrgWebSites { get; set; } = new List<OrgWebSite>();

    public virtual User? Parent { get; set; }

    public virtual ICollection<RecruiterGeneralInformation> RecruiterGeneralInformations { get; set; } = new List<RecruiterGeneralInformation>();

    public virtual ICollection<Referfriend> Referfriends { get; set; } = new List<Referfriend>();

    public virtual ICollection<RevealRequest> RevealRequestRecuriters { get; set; } = new List<RevealRequest>();

    public virtual ICollection<RevealRequest> RevealRequestSeekers { get; set; } = new List<RevealRequest>();

    public virtual ICollection<SaveApplicant> SaveApplicants { get; set; } = new List<SaveApplicant>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual ICollection<UserCertification> UserCertifications { get; set; } = new List<UserCertification>();

    public virtual ICollection<UserCoverLetter> UserCoverLetters { get; set; } = new List<UserCoverLetter>();

    public virtual ICollection<UserDiploma> UserDiplomas { get; set; } = new List<UserDiploma>();

    public virtual ICollection<UserDocument> UserDocuments { get; set; } = new List<UserDocument>();

    public virtual ICollection<UserEducation> UserEducations { get; set; } = new List<UserEducation>();

    public virtual ICollection<UserExperience> UserExperiences { get; set; } = new List<UserExperience>();

    public virtual ICollection<UserFcm> UserFcms { get; set; } = new List<UserFcm>();

    public virtual ICollection<UserIndustry> UserIndustries { get; set; } = new List<UserIndustry>();

    public virtual ICollection<UserKeyAchievement> UserKeyAchievements { get; set; } = new List<UserKeyAchievement>();

    public virtual ICollection<UserLanguage> UserLanguages { get; set; } = new List<UserLanguage>();

    public virtual ICollection<UserOtp> UserOtps { get; set; } = new List<UserOtp>();

    public virtual ICollection<UserPaymentCard> UserPaymentCards { get; set; } = new List<UserPaymentCard>();

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();

    public virtual ICollection<UserSetting> UserSettings { get; set; } = new List<UserSetting>();

    public virtual ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

    public virtual ICollection<UserTrainingCourse> UserTrainingCourses { get; set; } = new List<UserTrainingCourse>();

    public virtual ICollection<UserWorkPreference1> UserWorkPreference1s { get; set; } = new List<UserWorkPreference1>();

    public virtual ICollection<UserWorkPreference> UserWorkPreferences { get; set; } = new List<UserWorkPreference>();

    public virtual ICollection<UserWorkType> UserWorkTypes { get; set; } = new List<UserWorkType>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
