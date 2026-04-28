using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class ImployContext : DbContext
{
    public ImployContext()
    {
    }

    public ImployContext(DbContextOptions<ImployContext> options)
        : base(options)
    {
    }
    public DbSet<CandidateRanking> CandidateRankings { get; set; }
    public DbSet<CvEmbedding> CvEmbeddings { get; set; }
    public virtual DbSet<AdminSession> AdminSessions { get; set; }

    public virtual DbSet<Agency> Agencies { get; set; }

    public virtual DbSet<AggregatedCounter> AggregatedCounters { get; set; }

    public virtual DbSet<AihistoryUsage> AihistoryUsages { get; set; }

    public virtual DbSet<AiparsedUser> AiparsedUsers { get; set; }

    public virtual DbSet<AishortListParsedUser> AishortListParsedUsers { get; set; }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<AppSetting> AppSettings { get; set; }

    public virtual DbSet<AreaOfExpertise> AreaOfExpertises { get; set; }

    public virtual DbSet<Assessment> Assessments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Benefit> Benefits { get; set; }

    public virtual DbSet<Certification> Certifications { get; set; }

    public virtual DbSet<Chat> Chats { get; set; }

    public virtual DbSet<ChatSubscriptionHistory> ChatSubscriptionHistories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ClientPackageLog> ClientPackageLogs { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<CorrectionPair> CorrectionPairs { get; set; }

    public virtual DbSet<Counter> Counters { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<CountryPaymentAgency> CountryPaymentAgencies { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CvSubscriptionHistory> CvSubscriptionHistories { get; set; }

    public virtual DbSet<CvTemplate> CvTemplates { get; set; }

    public virtual DbSet<Degree> Degrees { get; set; }

    public virtual DbSet<Diploma> Diplomas { get; set; }

    public virtual DbSet<EmailLog> EmailLogs { get; set; }

    public virtual DbSet<ErrorLog> ErrorLogs { get; set; }

    public virtual DbSet<ExperienceYear> ExperienceYears { get; set; }

    public virtual DbSet<Faq> Faqs { get; set; }

    public virtual DbSet<Faqgrouping> Faqgroupings { get; set; }

    public virtual DbSet<Faqquestion> Faqquestions { get; set; }

    public virtual DbSet<Hash> Hashes { get; set; }

    public virtual DbSet<HrJobTitle> HrJobTitles { get; set; }

    public virtual DbSet<Industry> Industries { get; set; }

    public virtual DbSet<Interview> Interviews { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<Job1> Jobs1 { get; set; }

    public virtual DbSet<JobActiveHistory> JobActiveHistories { get; set; }

    public virtual DbSet<JobApplicant> JobApplicants { get; set; }

    public virtual DbSet<JobCategory> JobCategories { get; set; }

    public virtual DbSet<JobCriteria> JobCriterias { get; set; }

    public virtual DbSet<JobOffer> JobOffers { get; set; }

    public virtual DbSet<JobOfferReason> JobOfferReasons { get; set; }

    public virtual DbSet<JobParameter> JobParameters { get; set; }

    public virtual DbSet<JobQuestion> JobQuestions { get; set; }

    public virtual DbSet<JobQuestionAnswer> JobQuestionAnswers { get; set; }

    public virtual DbSet<JobQueue> JobQueues { get; set; }

    public virtual DbSet<JobReport> JobReports { get; set; }

    public virtual DbSet<JobSeekerInfo> JobSeekerInfos { get; set; }

    public virtual DbSet<JobSeekerStatus> JobSeekerStatuses { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<JobViewHistory> JobViewHistories { get; set; }

    public virtual DbSet<JobsAlertNotification> JobsAlertNotifications { get; set; }

    public virtual DbSet<KeyAchievement> KeyAchievements { get; set; }

    public virtual DbSet<Kpi> Kpis { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<List> Lists { get; set; }

    public virtual DbSet<LoginHistory> LoginHistorys { get; set; }

    public virtual DbSet<Major> Majors { get; set; }

    public virtual DbSet<MediaNews> MediaNews { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OperatingSystemSetting> OperatingSystemSettings { get; set; }

    public virtual DbSet<OrgCultureBenefit> OrgCultureBenefits { get; set; }

    public virtual DbSet<OrgDocument> OrgDocuments { get; set; }

    public virtual DbSet<OrgInfo> OrgInfos { get; set; }

    public virtual DbSet<OrgMissionVision> OrgMissionVisions { get; set; }

    public virtual DbSet<OrgWebSite> OrgWebSites { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<PackageLog> PackageLogs { get; set; }

    public virtual DbSet<PackagePrice> PackagePrices { get; set; }

    public virtual DbSet<PackageSetting> PackageSettings { get; set; }

    public virtual DbSet<PackageSpecification> PackageSpecifications { get; set; }

    public virtual DbSet<PaymentAgency> PaymentAgencies { get; set; }

    public virtual DbSet<PaymentTerm> PaymentTerms { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<PromoCode> PromoCodes { get; set; }

    public virtual DbSet<PromoCodeLog> PromoCodeLogs { get; set; }

    public virtual DbSet<QualificationLevel> QualificationLevels { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionType> QuestionTypes { get; set; }

    public virtual DbSet<Reason> Reasons { get; set; }

    public virtual DbSet<RecruiterGeneralInformation> RecruiterGeneralInformations { get; set; }

    public virtual DbSet<Referfriend> Referfriends { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<RevealRequest> RevealRequests { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SaveApplicant> SaveApplicants { get; set; }

    public virtual DbSet<Schema> Schemas { get; set; }

    public virtual DbSet<Score> Scores { get; set; }

    public virtual DbSet<SecModule> SecModules { get; set; }

    public virtual DbSet<Server> Servers { get; set; }

    public virtual DbSet<Set> Sets { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<SocialLogin> SocialLogins { get; set; }

    public virtual DbSet<Specification> Specifications { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    public virtual DbSet<SubscriptionSpecification> SubscriptionSpecifications { get; set; }

    public virtual DbSet<SubscriptionSpecificationNotification> SubscriptionSpecificationNotifications { get; set; }

    public virtual DbSet<TrainingProfession> TrainingProfessions { get; set; }

    public virtual DbSet<TraningMode> TraningModes { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserCareerInterest> UserCareerInterests { get; set; }

    public virtual DbSet<UserCertification> UserCertifications { get; set; }

    public virtual DbSet<UserCoverLetter> UserCoverLetters { get; set; }

    public virtual DbSet<UserDiploma> UserDiplomas { get; set; }

    public virtual DbSet<UserDocument> UserDocuments { get; set; }

    public virtual DbSet<UserEducation> UserEducations { get; set; }

    public virtual DbSet<UserExperience> UserExperiences { get; set; }

    public virtual DbSet<UserFcm> UserFcms { get; set; }

    public virtual DbSet<UserIndustry> UserIndustries { get; set; }

    public virtual DbSet<UserKeyAchievement> UserKeyAchievements { get; set; }

    public virtual DbSet<UserLanguage> UserLanguages { get; set; }

    public virtual DbSet<UserOtp> UserOtps { get; set; }

    public virtual DbSet<UserPaymentCard> UserPaymentCards { get; set; }

    public virtual DbSet<UserProject> UserProjects { get; set; }

    public virtual DbSet<UserSetting> UserSettings { get; set; }

    public virtual DbSet<UserSkill> UserSkills { get; set; }

    public virtual DbSet<UserTrainingCourse> UserTrainingCourses { get; set; }

    public virtual DbSet<UserWorkPreference> UserWorkPreferences { get; set; }

    public virtual DbSet<UserWorkPreference1> UserWorkPreferences1 { get; set; }

    public virtual DbSet<UserWorkPreferenceJobLevel> UserWorkPreferenceJobLevels { get; set; }

    public virtual DbSet<UserWorkPreferenceJobTitle> UserWorkPreferenceJobTitles { get; set; }

    public virtual DbSet<UserWorkPreferenceLocation> UserWorkPreferenceLocations { get; set; }

    public virtual DbSet<UserWorkPreferenceWorkType> UserWorkPreferenceWorkTypes { get; set; }

    public virtual DbSet<UserWorkType> UserWorkTypes { get; set; }

    public virtual DbSet<VisaStatus> VisaStatuses { get; set; }

    public virtual DbSet<WorkLocation> WorkLocations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=Imploy;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agency>(entity =>
        {
            entity.HasIndex(e => e.CityId, "IX_Agencies_CityId");

            entity.HasIndex(e => e.OrganizationId, "IX_Agencies_OrganizationId")
                .IsUnique()
                .HasFilter("([OrganizationId] IS NOT NULL)");

            entity.HasOne(d => d.City).WithMany(p => p.Agencies).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.Organization).WithOne(p => p.Agency).HasForeignKey<Agency>(d => d.OrganizationId);
        });

        modelBuilder.Entity<AggregatedCounter>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("PK_HangFire_CounterAggregated");

            entity.ToTable("AggregatedCounter", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_AggregatedCounter_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<AihistoryUsage>(entity =>
        {
            entity.ToTable("AIHistoryUsages");

            entity.HasIndex(e => e.UserId, "IX_AIHistoryUsages_UserId");

            entity.Property(e => e.AiactionId).HasColumnName("AIActionId");
            entity.Property(e => e.AifeatureId).HasColumnName("AIFeatureId");

            entity.HasOne(d => d.User).WithMany(p => p.AihistoryUsages).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AiparsedUser>(entity =>
        {
            entity.ToTable("AIParsedUsers");

            entity.HasIndex(e => e.UserId, "IX_AIParsedUsers_UserId").IsUnique();

            entity.HasOne(d => d.User).WithOne(p => p.AiparsedUser).HasForeignKey<AiparsedUser>(d => d.UserId);
        });

        modelBuilder.Entity<AishortListParsedUser>(entity =>
        {
            entity.ToTable("AIShortListParsedUsers");

            entity.HasIndex(e => e.JobId, "IX_AIShortListParsedUsers_JobId");

            entity.HasIndex(e => e.UserId, "IX_AIShortListParsedUsers_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.AishortListParsedUsers).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.User).WithMany(p => p.AishortListParsedUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Alerts_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.Alerts).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AppSetting>(entity =>
        {
            entity.HasIndex(e => e.ParentId, "IX_AppSettings_ParentId");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<AreaOfExpertise>(entity =>
        {
            entity.HasIndex(e => e.ExperienceYearId, "IX_AreaOfExpertises_ExperienceYearId");

            entity.HasIndex(e => e.MajorId, "IX_AreaOfExpertises_MajorId");

            entity.HasIndex(e => e.UserId, "IX_AreaOfExpertises_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.ExperienceYear).WithMany(p => p.AreaOfExpertises).HasForeignKey(d => d.ExperienceYearId);

            entity.HasOne(d => d.Major).WithMany(p => p.AreaOfExpertises).HasForeignKey(d => d.MajorId);

            entity.HasOne(d => d.User).WithMany(p => p.AreaOfExpertises).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Assessment>(entity =>
        {
            entity.HasIndex(e => e.InterviewId, "IX_Assessments_InterviewId");

            entity.HasIndex(e => e.UserId, "IX_Assessments_UserId");

            entity.HasOne(d => d.Interview).WithMany(p => p.Assessments).HasForeignKey(d => d.InterviewId);

            entity.HasOne(d => d.User).WithMany(p => p.Assessments).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Benefit>(entity =>
        {
            entity.HasMany(d => d.JobOffers).WithMany(p => p.Benefits)
                .UsingEntity<Dictionary<string, object>>(
                    "BenefitJobOffer",
                    r => r.HasOne<JobOffer>().WithMany()
                        .HasForeignKey("JobOffersId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Benefit>().WithMany().HasForeignKey("BenefitsId"),
                    j =>
                    {
                        j.HasKey("BenefitsId", "JobOffersId");
                        j.ToTable("BenefitJobOffer");
                        j.HasIndex(new[] { "JobOffersId" }, "IX_BenefitJobOffer_JobOffersId");
                    });

            entity.HasMany(d => d.Jobs).WithMany(p => p.Benefits)
                .UsingEntity<Dictionary<string, object>>(
                    "BenefitJob",
                    r => r.HasOne<Job>().WithMany().HasForeignKey("JobsId"),
                    l => l.HasOne<Benefit>().WithMany().HasForeignKey("BenefitsId"),
                    j =>
                    {
                        j.HasKey("BenefitsId", "JobsId");
                        j.ToTable("BenefitJob");
                        j.HasIndex(new[] { "JobsId" }, "IX_BenefitJob_JobsId");
                    });

            entity.HasMany(d => d.OrgCultureBenefits).WithMany(p => p.Benefits)
                .UsingEntity<Dictionary<string, object>>(
                    "BenefitOrgCultureBenefit",
                    r => r.HasOne<OrgCultureBenefit>().WithMany().HasForeignKey("OrgCultureBenefitsId"),
                    l => l.HasOne<Benefit>().WithMany().HasForeignKey("BenefitsId"),
                    j =>
                    {
                        j.HasKey("BenefitsId", "OrgCultureBenefitsId");
                        j.ToTable("BenefitOrgCultureBenefits");
                        j.HasIndex(new[] { "OrgCultureBenefitsId" }, "IX_BenefitOrgCultureBenefits_OrgCultureBenefitsId");
                    });
        });

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.HasIndex(e => e.InterviewId, "IX_Chats_InterviewId");

            entity.HasIndex(e => e.JobId, "IX_Chats_JobId");

            entity.HasIndex(e => e.ReceiverId, "IX_Chats_ReceiverId");

            entity.HasIndex(e => e.SenderId, "IX_Chats_SenderId");

            entity.Property(e => e.IsRead).HasColumnName("isRead");

            entity.HasOne(d => d.Interview).WithMany(p => p.Chats).HasForeignKey(d => d.InterviewId);

            entity.HasOne(d => d.Job).WithMany(p => p.Chats).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Receiver).WithMany(p => p.ChatReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Sender).WithMany(p => p.ChatSenders)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<ChatSubscriptionHistory>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_ChatSubscriptionHistories_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.ChatSubscriptionHistories).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_Cities_CountryId");

            entity.HasOne(d => d.Country).WithMany(p => p.Cities).HasForeignKey(d => d.CountryId);
        });

        modelBuilder.Entity<ClientPackageLog>(entity =>
        {
            entity.HasIndex(e => e.ClientPackageId, "IX_ClientPackageLogs_ClientPackageId");

            entity.HasOne(d => d.ClientPackage).WithMany(p => p.ClientPackageLogs).HasForeignKey(d => d.ClientPackageId);
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Contacts_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.Contacts).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Counter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Counter", "HangFire");

            entity.HasIndex(e => e.Key, "CX_HangFire_Counter").IsClustered();

            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
            entity.Property(e => e.Key).HasMaxLength(100);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasIndex(e => e.UserCareerInterestId, "IX_Countries_UserCareerInterestId");

            entity.Property(e => e.DynamicRecruiterVerification).HasDefaultValue(true);

            entity.HasOne(d => d.UserCareerInterest).WithMany(p => p.Countries).HasForeignKey(d => d.UserCareerInterestId);
        });

        modelBuilder.Entity<CountryPaymentAgency>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_CountryPaymentAgencies_CountryId");

            entity.HasIndex(e => e.PaymentAgencyId, "IX_CountryPaymentAgencies_PaymentAgencyId");

            entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Country).WithMany(p => p.CountryPaymentAgencies).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.PaymentAgency).WithMany(p => p.CountryPaymentAgencies).HasForeignKey(d => d.PaymentAgencyId);
        });

        modelBuilder.Entity<CvSubscriptionHistory>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_CvSubscriptionHistories_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.CvSubscriptionHistories).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.Property(e => e.Otp).HasColumnName("OTP");
        });

        modelBuilder.Entity<ErrorLog>(entity =>
        {
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
        });

        modelBuilder.Entity<Faq>(entity =>
        {
            entity.ToTable("FAQs");

            entity.Property(e => e.AnswerAr).HasColumnName("AnswerAR");
            entity.Property(e => e.QuestionAr).HasColumnName("QuestionAR");
        });

        modelBuilder.Entity<Faqgrouping>(entity =>
        {
            entity.ToTable("FAQGroupings");
        });

        modelBuilder.Entity<Faqquestion>(entity =>
        {
            entity.ToTable("FAQquestions");

            entity.HasIndex(e => e.FaqgroupingId, "IX_FAQquestions_FAQGroupingId");

            entity.Property(e => e.AnswerAr).HasColumnName("AnswerAR");
            entity.Property(e => e.FaqgroupingId).HasColumnName("FAQGroupingId");
            entity.Property(e => e.QuestionAr).HasColumnName("QuestionAR");

            entity.HasOne(d => d.Faqgrouping).WithMany(p => p.Faqquestions).HasForeignKey(d => d.FaqgroupingId);
        });

        modelBuilder.Entity<Hash>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Field }).HasName("PK_HangFire_Hash");

            entity.ToTable("Hash", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Hash_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Field).HasMaxLength(100);
        });

        modelBuilder.Entity<Industry>(entity =>
        {
            entity.ToTable("Industry");

            entity.HasIndex(e => e.UserCareerInterestId, "IX_Industry_UserCareerInterestId");

            entity.HasOne(d => d.UserCareerInterest).WithMany(p => p.Industries).HasForeignKey(d => d.UserCareerInterestId);
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_Interviews_JobId");

            entity.HasIndex(e => e.JobTitleId, "IX_Interviews_JobTitleId");

            entity.HasIndex(e => e.OrganizationId, "IX_Interviews_OrganizationId");

            entity.HasIndex(e => e.ReasonId, "IX_Interviews_ReasonId");

            entity.HasIndex(e => e.UserId, "IX_Interviews_UserId");

            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.HasOne(d => d.Job).WithMany(p => p.Interviews).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Organization).WithMany(p => p.InterviewOrganizations).HasForeignKey(d => d.OrganizationId);

            entity.HasOne(d => d.Reason).WithMany(p => p.Interviews).HasForeignKey(d => d.ReasonId);

            entity.HasOne(d => d.User).WithMany(p => p.InterviewUsers).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasIndex(e => e.CityId, "IX_Jobs_CityId");

            entity.HasIndex(e => e.ContractPeriodId, "IX_Jobs_ContractPeriodId");

            entity.HasIndex(e => e.CountryId, "IX_Jobs_CountryId");

            entity.HasIndex(e => e.JobCategoryId, "IX_Jobs_JobCategoryId");

            entity.HasIndex(e => e.JobTitleId, "IX_Jobs_JobTitleId");

            entity.HasIndex(e => e.OwnerId, "IX_Jobs_OwnerId");

            entity.HasIndex(e => e.SkillId, "IX_Jobs_SkillId");

            entity.Property(e => e.AishortList).HasColumnName("AIShortList");

            entity.HasOne(d => d.City).WithMany(p => p.Jobs).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.ContractPeriod).WithMany(p => p.Jobs).HasForeignKey(d => d.ContractPeriodId);

            entity.HasOne(d => d.Country).WithMany(p => p.Jobs).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.JobCategory).WithMany(p => p.Jobs).HasForeignKey(d => d.JobCategoryId);

            entity.HasOne(d => d.JobTitle).WithMany(p => p.Jobs).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.Owner).WithMany(p => p.Jobs).HasForeignKey(d => d.OwnerId);

            entity.HasOne(d => d.Skill).WithMany(p => p.Jobs).HasForeignKey(d => d.SkillId);
        });

        modelBuilder.Entity<Job1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Job");

            entity.ToTable("Job", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Job_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => e.StateName, "IX_HangFire_Job_StateName").HasFilter("([StateName] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
            entity.Property(e => e.StateName).HasMaxLength(20);
        });

        modelBuilder.Entity<JobActiveHistory>(entity =>
        {
            entity.ToTable("JobActiveHistory");

            entity.HasOne(d => d.Job).WithMany(p => p.JobActiveHistories).HasForeignKey(d => d.JobId);
        });

        modelBuilder.Entity<JobApplicant>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_JobApplicants_JobId");

            entity.HasIndex(e => e.SubscriptionId, "IX_JobApplicants_SubscriptionId");

            entity.HasIndex(e => e.UserId, "IX_JobApplicants_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.JobApplicants)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Subscription).WithMany(p => p.JobApplicants).HasForeignKey(d => d.SubscriptionId);

            entity.HasOne(d => d.User).WithMany(p => p.JobApplicants)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<JobCategory>(entity =>
        {
            entity.HasIndex(e => e.NameAr, "IX_JobCategories_NameAr")
                .IsUnique()
                .HasFilter("([NameAr] IS NOT NULL)");

            entity.HasIndex(e => e.NameEn, "IX_JobCategories_NameEn")
                .IsUnique()
                .HasFilter("([NameEn] IS NOT NULL)");
        });

        modelBuilder.Entity<JobCriteria>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_JobCriterias_JobId");

            entity.HasOne(d => d.Job).WithMany(p => p.JobCriteria).HasForeignKey(d => d.JobId);
        });

        modelBuilder.Entity<JobOffer>(entity =>
        {
            entity.HasIndex(e => e.CurrencyCountryId, "IX_JobOffers_CurrencyCountryId");

            entity.HasIndex(e => e.JobCategoryId, "IX_JobOffers_JobCategoryId");

            entity.HasIndex(e => e.JobId, "IX_JobOffers_JobId");

            entity.HasIndex(e => e.JobSeekerId, "IX_JobOffers_JobSeekerId");

            entity.HasIndex(e => e.JobTitleId, "IX_JobOffers_JobTitleId");

            entity.HasIndex(e => e.OrganizationId, "IX_JobOffers_OrganizationId");

            entity.HasIndex(e => e.UserId, "IX_JobOffers_UserId");

            entity.HasOne(d => d.CurrencyCountry).WithMany(p => p.JobOffers).HasForeignKey(d => d.CurrencyCountryId);

            entity.HasOne(d => d.JobCategory).WithMany(p => p.JobOffers).HasForeignKey(d => d.JobCategoryId);

            entity.HasOne(d => d.Job).WithMany(p => p.JobOffers).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.JobSeeker).WithMany(p => p.JobOfferJobSeekers)
                .HasForeignKey(d => d.JobSeekerId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.JobTitle).WithMany(p => p.JobOffers).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.Organization).WithMany(p => p.JobOfferOrganizations)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.User).WithMany(p => p.JobOfferUsers).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<JobOfferReason>(entity =>
        {
            entity.HasIndex(e => e.JobOfferId, "IX_JobOfferReasons_JobOfferId");

            entity.HasIndex(e => e.ReasonId, "IX_JobOfferReasons_ReasonId");

            entity.HasOne(d => d.JobOffer).WithMany(p => p.JobOfferReasons).HasForeignKey(d => d.JobOfferId);

            entity.HasOne(d => d.Reason).WithMany(p => p.JobOfferReasons).HasForeignKey(d => d.ReasonId);
        });

        modelBuilder.Entity<JobParameter>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Name }).HasName("PK_HangFire_JobParameter");

            entity.ToTable("JobParameter", "HangFire");

            entity.Property(e => e.Name).HasMaxLength(40);

            entity.HasOne(d => d.Job).WithMany(p => p.JobParameters)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_JobParameter_Job");
        });

        modelBuilder.Entity<JobQuestion>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_JobQuestions_JobId");

            entity.HasIndex(e => e.QuestionId, "IX_JobQuestions_QuestionId");

            entity.HasOne(d => d.Job).WithMany(p => p.JobQuestions).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Question).WithMany(p => p.JobQuestions).HasForeignKey(d => d.QuestionId);
        });

        modelBuilder.Entity<JobQuestionAnswer>(entity =>
        {
            entity.HasIndex(e => e.JobQuestionId, "IX_JobQuestionAnswers_JobQuestionId");

            entity.HasIndex(e => e.UserId, "IX_JobQuestionAnswers_UserId");

            entity.HasOne(d => d.JobQuestion).WithMany(p => p.JobQuestionAnswers).HasForeignKey(d => d.JobQuestionId);

            entity.HasOne(d => d.User).WithMany(p => p.JobQuestionAnswers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<JobQueue>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("JobQueue", "HangFire");

            entity.HasIndex(e => e.FetchedAt, "ClusteredIndex-20240117-010929").IsClustered();

            entity.Property(e => e.FetchedAt).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Queue).HasMaxLength(50);
        });

        modelBuilder.Entity<JobReport>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_JobReports_JobId");

            entity.HasIndex(e => e.UserId, "IX_JobReports_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.JobReports).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.User).WithMany(p => p.JobReports)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<JobSeekerInfo>(entity =>
        {
            entity.HasIndex(e => e.JobSeekerId, "IX_JobSeekerInfos_JobSeekerId").IsUnique();

            entity.HasIndex(e => e.JobTitleId, "IX_JobSeekerInfos_JobTitleId");

            entity.HasIndex(e => e.NationalityId, "IX_JobSeekerInfos_NationalityId");

            entity.HasIndex(e => e.VisaStatusId, "IX_JobSeekerInfos_VisaStatusId");

            entity.HasOne(d => d.JobSeeker).WithOne(p => p.JobSeekerInfo).HasForeignKey<JobSeekerInfo>(d => d.JobSeekerId);

            entity.HasOne(d => d.JobTitle).WithMany(p => p.JobSeekerInfos).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.Nationality).WithMany(p => p.JobSeekerInfos).HasForeignKey(d => d.NationalityId);

            entity.HasOne(d => d.VisaStatus).WithMany(p => p.JobSeekerInfos).HasForeignKey(d => d.VisaStatusId);
        });

        modelBuilder.Entity<JobSeekerStatus>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_JobSeekerStatuses_JobId");

            entity.HasIndex(e => e.OrganizationId, "IX_JobSeekerStatuses_OrganizationId");

            entity.HasIndex(e => e.UserId, "IX_JobSeekerStatuses_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.JobSeekerStatuses).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Organization).WithMany(p => p.JobSeekerStatusOrganizations).HasForeignKey(d => d.OrganizationId);

            entity.HasOne(d => d.User).WithMany(p => p.JobSeekerStatusUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.HasIndex(e => new { e.NameAr, e.JobCategoryId }, "IX_JobTitles_NameAr_JobCategoryId");

            entity.HasIndex(e => new { e.NameEn, e.JobCategoryId }, "IX_JobTitles_NameEn_JobCategoryId");

            entity.Property(e => e.Status).HasDefaultValue(true);

            entity.HasOne(d => d.JobCategory).WithMany(p => p.JobTitles).HasForeignKey(d => d.JobCategoryId);
        });

        modelBuilder.Entity<JobViewHistory>(entity =>
        {
            entity.ToTable("JobViewHistory");

            entity.HasOne(d => d.Job).WithMany(p => p.JobViewHistories).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.User).WithMany(p => p.JobViewHistories).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<JobsAlertNotification>(entity =>
        {
            entity.HasIndex(e => e.AlertId, "IX_JobsAlertNotifications_AlertId");

            entity.HasIndex(e => e.JobId, "IX_JobsAlertNotifications_JobId");

            entity.HasIndex(e => e.NotificationId, "IX_JobsAlertNotifications_NotificationId");

            entity.HasOne(d => d.Alert).WithMany(p => p.JobsAlertNotifications)
                .HasForeignKey(d => d.AlertId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Job).WithMany(p => p.JobsAlertNotifications)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Notification).WithMany(p => p.JobsAlertNotifications).HasForeignKey(d => d.NotificationId);
        });

        modelBuilder.Entity<KeyAchievement>(entity =>
        {
            entity.HasIndex(e => e.KpiId, "IX_KeyAchievements_KpiId");

            entity.HasIndex(e => e.UnitId, "IX_KeyAchievements_UnitId");

            entity.HasIndex(e => e.UserId, "IX_KeyAchievements_UserId");

            entity.Property(e => e.UnitValue).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Kpi).WithMany(p => p.KeyAchievements).HasForeignKey(d => d.KpiId);

            entity.HasOne(d => d.Unit).WithMany(p => p.KeyAchievements).HasForeignKey(d => d.UnitId);

            entity.HasOne(d => d.User).WithMany(p => p.KeyAchievements).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Kpi>(entity =>
        {
            entity.HasIndex(e => e.MajorId, "IX_Kpis_MajorId");

            entity.HasOne(d => d.Major).WithMany(p => p.Kpis).HasForeignKey(d => d.MajorId);
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Id }).HasName("PK_HangFire_List");

            entity.ToTable("List", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_List_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<LoginHistory>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_LoginHistorys_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.LoginHistories).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_Notifications_JobId");

            entity.HasIndex(e => e.SenderId, "IX_Notifications_SenderId");

            entity.HasIndex(e => e.UserId, "IX_Notifications_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.Notifications).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Sender).WithMany(p => p.NotificationSenders).HasForeignKey(d => d.SenderId);

            entity.HasOne(d => d.User).WithMany(p => p.NotificationUsers).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<OrgCultureBenefit>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_OrgCultureBenefits_UserId").IsUnique();

            entity.HasOne(d => d.User).WithOne(p => p.OrgCultureBenefit).HasForeignKey<OrgCultureBenefit>(d => d.UserId);
        });

        modelBuilder.Entity<OrgDocument>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_OrgDocuments_CountryId");

            entity.Property(e => e.Status).HasDefaultValue(1);

            entity.HasOne(d => d.Country).WithMany(p => p.OrgDocuments).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.User).WithMany(p => p.OrgDocuments).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<OrgInfo>(entity =>
        {
            entity.HasIndex(e => e.CurrencyCountryId, "IX_OrgInfos_CurrencyCountryId");

            entity.HasIndex(e => e.OrganizationId, "IX_OrgInfos_OrganizationId").IsUnique();

            entity.HasIndex(e => e.SizeId, "IX_OrgInfos_SizeId");

            entity.HasOne(d => d.CurrencyCountry).WithMany(p => p.OrgInfos).HasForeignKey(d => d.CurrencyCountryId);

            entity.HasOne(d => d.Organization).WithOne(p => p.OrgInfo).HasForeignKey<OrgInfo>(d => d.OrganizationId);

            entity.HasOne(d => d.Size).WithMany(p => p.OrgInfos).HasForeignKey(d => d.SizeId);
        });

        modelBuilder.Entity<OrgMissionVision>(entity =>
        {
            entity.ToTable("OrgMissionVision");

            entity.HasIndex(e => e.UserId, "IX_OrgMissionVision_UserId").IsUnique();

            entity.HasOne(d => d.User).WithOne(p => p.OrgMissionVision).HasForeignKey<OrgMissionVision>(d => d.UserId);
        });

        modelBuilder.Entity<OrgWebSite>(entity =>
        {
            entity.HasIndex(e => e.OrganizationId, "IX_OrgWebSites_OrganizationId");

            entity.HasOne(d => d.Organization).WithMany(p => p.OrgWebSites).HasForeignKey(d => d.OrganizationId);
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_Packages_CountryId");

            entity.Property(e => e.DefaultPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DescriptionAr).HasMaxLength(500);
            entity.Property(e => e.DescriptionEn).HasMaxLength(500);
            entity.Property(e => e.NameAr)
                .HasMaxLength(100)
                .HasDefaultValue("");
            entity.Property(e => e.NameEn).HasMaxLength(100);

            entity.HasOne(d => d.Country).WithMany(p => p.Packages).HasForeignKey(d => d.CountryId);
        });

        modelBuilder.Entity<PackageLog>(entity =>
        {
            entity.HasIndex(e => e.PackageId, "IX_PackageLogs_PackageId");

            entity.HasOne(d => d.Package).WithMany(p => p.PackageLogs).HasForeignKey(d => d.PackageId);
        });

        modelBuilder.Entity<PackagePrice>(entity =>
        {
            entity.ToTable("PackagePrice");

            entity.HasIndex(e => e.CountryId, "IX_PackagePrice_CountryId");

            entity.HasIndex(e => e.PackageId, "IX_PackagePrice_PackageId");

            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Country).WithMany(p => p.PackagePrices).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.Package).WithMany(p => p.PackagePrices).HasForeignKey(d => d.PackageId);
        });

        modelBuilder.Entity<PackageSetting>(entity =>
        {
            entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Taxes).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<PackageSpecification>(entity =>
        {
            entity.HasIndex(e => e.PackageId, "IX_PackageSpecifications_PackageId");

            entity.HasIndex(e => e.SpecificationId, "IX_PackageSpecifications_SpecificationId");

            entity.HasOne(d => d.Package).WithMany(p => p.PackageSpecifications).HasForeignKey(d => d.PackageId);

            entity.HasOne(d => d.Specification).WithMany(p => p.PackageSpecifications).HasForeignKey(d => d.SpecificationId);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasIndex(e => e.SecModuleId, "IX_Permissions_SecModuleId");

            entity.HasOne(d => d.SecModule).WithMany(p => p.Permissions).HasForeignKey(d => d.SecModuleId);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasIndex(e => e.CurrencyCountryId, "IX_Projects_CurrencyCountryId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.CurrencyCountry).WithMany(p => p.Projects).HasForeignKey(d => d.CurrencyCountryId);
        });

        modelBuilder.Entity<PromoCode>(entity =>
        {
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<PromoCodeLog>(entity =>
        {
            entity.HasIndex(e => e.PromoCodeId, "IX_PromoCodeLogs_PromoCodeId");

            entity.HasOne(d => d.PromoCode).WithMany(p => p.PromoCodeLogs).HasForeignKey(d => d.PromoCodeId);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasIndex(e => e.QuestionTypeId, "IX_Questions_QuestionTypeId");

            entity.HasOne(d => d.QuestionType).WithMany(p => p.Questions).HasForeignKey(d => d.QuestionTypeId);
        });

        modelBuilder.Entity<RecruiterGeneralInformation>(entity =>
        {
            entity.HasIndex(e => e.CountryId, "IX_RecruiterGeneralInformations_CountryId");

            entity.HasIndex(e => e.HrJobTitleId, "IX_RecruiterGeneralInformations_HrJobTitleId");

            entity.HasIndex(e => e.UserId, "IX_RecruiterGeneralInformations_UserId");

            entity.HasOne(d => d.Country).WithMany(p => p.RecruiterGeneralInformations).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.HrJobTitle).WithMany(p => p.RecruiterGeneralInformations).HasForeignKey(d => d.HrJobTitleId);

            entity.HasOne(d => d.User).WithMany(p => p.RecruiterGeneralInformations).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Referfriend>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_Referfriends_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.Referfriends).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<RevealRequest>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_RevealRequests_JobId");

            entity.HasIndex(e => e.RecuriterId, "IX_RevealRequests_RecuriterId");

            entity.HasIndex(e => e.SeekerId, "IX_RevealRequests_SeekerId");

            entity.HasOne(d => d.Job).WithMany(p => p.RevealRequests).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.Recuriter).WithMany(p => p.RevealRequestRecuriters)
                .HasForeignKey(d => d.RecuriterId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Seeker).WithMany(p => p.RevealRequestSeekers)
                .HasForeignKey(d => d.SeekerId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasIndex(e => e.PermissionId, "IX_RolePermissions_PermissionId");

            entity.HasIndex(e => e.RoleId, "IX_RolePermissions_RoleId");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions).HasForeignKey(d => d.PermissionId);

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<SaveApplicant>(entity =>
        {
            entity.HasIndex(e => e.JobSeekerId, "IX_SaveApplicants_JobSeekerId");

            entity.HasOne(d => d.JobSeeker).WithMany(p => p.SaveApplicants).HasForeignKey(d => d.JobSeekerId);
        });

        modelBuilder.Entity<Schema>(entity =>
        {
            entity.HasKey(e => e.Version).HasName("PK_HangFire_Schema");

            entity.ToTable("Schema", "HangFire");

            entity.Property(e => e.Version).ValueGeneratedNever();
        });

        modelBuilder.Entity<SecModule>(entity =>
        {
            entity.HasIndex(e => e.ParentId, "IX_SecModules_ParentId");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<Server>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HangFire_Server");

            entity.ToTable("Server", "HangFire");

            entity.HasIndex(e => e.LastHeartbeat, "IX_HangFire_Server_LastHeartbeat");

            entity.Property(e => e.Id).HasMaxLength(200);
            entity.Property(e => e.LastHeartbeat).HasColumnType("datetime");
        });

        modelBuilder.Entity<Set>(entity =>
        {
            entity.HasKey(e => new { e.Key, e.Value }).HasName("PK_HangFire_Set");

            entity.ToTable("Set", "HangFire");

            entity.HasIndex(e => e.ExpireAt, "IX_HangFire_Set_ExpireAt").HasFilter("([ExpireAt] IS NOT NULL)");

            entity.HasIndex(e => new { e.Key, e.Score }, "IX_HangFire_Set_Score");

            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(256);
            entity.Property(e => e.ExpireAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasIndex(e => e.ParentId, "IX_Settings_ParentId");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasIndex(e => e.Id, "NonClusteredIndex-20240627-102507");
        });

        modelBuilder.Entity<Specification>(entity =>
        {
            entity.Property(e => e.ArDescription).HasMaxLength(500);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.Id }).HasName("PK_HangFire_State");

            entity.ToTable("State", "HangFire");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.Reason).HasMaxLength(100);

            entity.HasOne(d => d.Job).WithMany(p => p.States)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_HangFire_State_Job");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasIndex(e => e.CurrencyId, "IX_Subscriptions_CurrencyId");

            entity.HasIndex(e => e.PackageId, "IX_Subscriptions_PackageId");

            entity.HasIndex(e => e.PaymentTermId, "IX_Subscriptions_PaymentTermId");

            entity.HasIndex(e => e.PromoCodeId, "IX_Subscriptions_PromoCodeId");

            entity.HasIndex(e => e.UserId, "IX_Subscriptions_UserId");

            entity.HasIndex(e => e.UserPaymentCardId, "IX_Subscriptions_UserPaymentCardId");

            entity.Property(e => e.Fees).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FeesAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.OriginalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaymentTermId).HasDefaultValue(1);
            entity.Property(e => e.PriceAfterDiscount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PriceAfterPromocode).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PromocodeAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Tax).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Currency).WithMany(p => p.Subscriptions).HasForeignKey(d => d.CurrencyId);

            entity.HasOne(d => d.Package).WithMany(p => p.Subscriptions).HasForeignKey(d => d.PackageId);

            entity.HasOne(d => d.PaymentTerm).WithMany(p => p.Subscriptions).HasForeignKey(d => d.PaymentTermId);

            entity.HasOne(d => d.PromoCode).WithMany(p => p.Subscriptions).HasForeignKey(d => d.PromoCodeId);

            entity.HasOne(d => d.User).WithMany(p => p.Subscriptions).HasForeignKey(d => d.UserId);

            entity.HasOne(d => d.UserPaymentCard).WithMany(p => p.Subscriptions).HasForeignKey(d => d.UserPaymentCardId);
        });

        modelBuilder.Entity<SubscriptionSpecification>(entity =>
        {
            entity.HasIndex(e => e.SpecificationId, "IX_SubscriptionSpecifications_SpecificationId");

            entity.HasIndex(e => e.SubscriptionId, "IX_SubscriptionSpecifications_SubscriptionId");

            entity.HasOne(d => d.Specification).WithMany(p => p.SubscriptionSpecifications).HasForeignKey(d => d.SpecificationId);

            entity.HasOne(d => d.Subscription).WithMany(p => p.SubscriptionSpecifications).HasForeignKey(d => d.SubscriptionId);
        });

        modelBuilder.Entity<SubscriptionSpecificationNotification>(entity =>
        {
            entity.HasIndex(e => e.SubscriptionSpecificationId, "IX_SubscriptionSpecificationNotifications_SubscriptionSpecificationId");

            entity.HasOne(d => d.SubscriptionSpecification).WithMany(p => p.SubscriptionSpecificationNotifications).HasForeignKey(d => d.SubscriptionSpecificationId);
        });

        modelBuilder.Entity<TrainingProfession>(entity =>
        {
            entity.ToTable("TrainingProfession");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.CityId, "IX_Users_CityId");

            entity.HasIndex(e => e.CountryId, "IX_Users_CountryId");

            entity.HasIndex(e => e.Email, "IX_Users_Email").HasFilter("([IsDeleted]=(0))");

            entity.HasIndex(e => new { e.Email, e.IsDeleted }, "IX_Users_Email_IsDeleted");

            entity.HasIndex(e => e.LoginCountryId, "IX_Users_LoginCountryId");

            entity.HasIndex(e => e.ParentId, "IX_Users_ParentId");

            entity.HasOne(d => d.City).WithMany(p => p.Users).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.Country).WithMany(p => p.UserCountries).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.LoginCountry).WithMany(p => p.UserLoginCountries).HasForeignKey(d => d.LoginCountryId);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "RoleUser",
                    r => r.HasOne<Role>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<User>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("RoleUsers");
                        j.HasIndex(new[] { "RoleId" }, "IX_RoleUsers_RoleId");
                    });
        });

        modelBuilder.Entity<UserCertification>(entity =>
        {
            entity.HasIndex(e => e.AgencyId, "IX_UserCertifications_AgencyId");

            entity.HasIndex(e => e.CertificationId, "IX_UserCertifications_CertificationId");

            entity.HasIndex(e => e.IndustryId, "IX_UserCertifications_IndustryId");

            entity.HasIndex(e => e.UserId, "IX_UserCertifications_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserCertifications).HasForeignKey(d => d.AgencyId);

            entity.HasOne(d => d.Certification).WithMany(p => p.UserCertifications).HasForeignKey(d => d.CertificationId);

            entity.HasOne(d => d.Industry).WithMany(p => p.UserCertifications).HasForeignKey(d => d.IndustryId);

            entity.HasOne(d => d.User).WithMany(p => p.UserCertifications).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserCoverLetter>(entity =>
        {
            entity.HasIndex(e => e.JobId, "IX_UserCoverLetters_JobId");

            entity.HasIndex(e => e.UserId, "IX_UserCoverLetters_UserId");

            entity.HasOne(d => d.Job).WithMany(p => p.UserCoverLetters).HasForeignKey(d => d.JobId);

            entity.HasOne(d => d.User).WithMany(p => p.UserCoverLetters)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<UserDiploma>(entity =>
        {
            entity.HasIndex(e => e.AgencyId, "IX_UserDiplomas_AgencyId");

            entity.HasIndex(e => e.CityId, "IX_UserDiplomas_CityId");

            entity.HasIndex(e => e.CountryId, "IX_UserDiplomas_CountryId");

            entity.HasIndex(e => e.DiplomaId, "IX_UserDiplomas_DiplomaId");

            entity.HasIndex(e => e.IndustryId, "IX_UserDiplomas_IndustryId");

            entity.HasIndex(e => e.MajorId, "IX_UserDiplomas_MajorId");

            entity.HasIndex(e => e.UserId, "IX_UserDiplomas_UserId");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.AgencyId);

            entity.HasOne(d => d.City).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.Country).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.CountryId);

            entity.HasOne(d => d.Diploma).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.DiplomaId);

            entity.HasOne(d => d.Industry).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.IndustryId);

            entity.HasOne(d => d.Major).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.MajorId);

            entity.HasOne(d => d.User).WithMany(p => p.UserDiplomas).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserDocument>(entity =>
        {
            entity.ToTable("UserDocument");

            entity.HasIndex(e => e.UserId, "IX_UserDocument_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.UserDocuments).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserEducation>(entity =>
        {
            entity.HasIndex(e => e.AgencyId, "IX_UserEducations_AgencyId");

            entity.HasIndex(e => e.CityId, "IX_UserEducations_CityId");

            entity.HasIndex(e => e.MajorId, "IX_UserEducations_MajorId");

            entity.HasIndex(e => e.QualificationLevelId, "IX_UserEducations_QualificationLevelId");

            entity.HasIndex(e => e.UserId, "IX_UserEducations_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserEducations).HasForeignKey(d => d.AgencyId);

            entity.HasOne(d => d.City).WithMany(p => p.UserEducations).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.Major).WithMany(p => p.UserEducations).HasForeignKey(d => d.MajorId);

            entity.HasOne(d => d.QualificationLevel).WithMany(p => p.UserEducations).HasForeignKey(d => d.QualificationLevelId);

            entity.HasOne(d => d.User).WithMany(p => p.UserEducations).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserExperience>(entity =>
        {
            entity.HasIndex(e => e.AgencyId, "IX_UserExperiences_AgencyId");

            entity.HasIndex(e => e.CityId, "IX_UserExperiences_CityId");

            entity.HasIndex(e => e.CurrencyCountryId, "IX_UserExperiences_CurrencyCountryId");

            entity.HasIndex(e => e.IndustryId, "IX_UserExperiences_IndustryId");

            entity.HasIndex(e => e.JobTitleId, "IX_UserExperiences_JobTitleId");

            entity.HasIndex(e => e.UserId, "IX_UserExperiences_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserExperiences).HasForeignKey(d => d.AgencyId);

            entity.HasOne(d => d.City).WithMany(p => p.UserExperiences).HasForeignKey(d => d.CityId);

            entity.HasOne(d => d.CurrencyCountry).WithMany(p => p.UserExperiences).HasForeignKey(d => d.CurrencyCountryId);

            entity.HasOne(d => d.Industry).WithMany(p => p.UserExperiences).HasForeignKey(d => d.IndustryId);

            entity.HasOne(d => d.JobTitle).WithMany(p => p.UserExperiences).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.User).WithMany(p => p.UserExperiences).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserFcm>(entity =>
        {
            entity.ToTable("UserFCMs");

            entity.HasIndex(e => e.UserId, "IX_UserFCMs_UserId");

            entity.Property(e => e.Fcm).HasColumnName("FCM");

            entity.HasOne(d => d.User).WithMany(p => p.UserFcms).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserIndustry>(entity =>
        {
            entity.HasIndex(e => e.IndustryId, "IX_UserIndustries_IndustryId");

            entity.HasIndex(e => e.OrgId, "IX_UserIndustries_OrgId");

            entity.HasOne(d => d.Industry).WithMany(p => p.UserIndustries).HasForeignKey(d => d.IndustryId);

            entity.HasOne(d => d.Org).WithMany(p => p.UserIndustries).HasForeignKey(d => d.OrgId);
        });

        modelBuilder.Entity<UserKeyAchievement>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_UserKeyAchievements_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.User).WithMany(p => p.UserKeyAchievements).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserLanguage>(entity =>
        {
            entity.HasIndex(e => e.LanguageId, "IX_UserLanguages_LanguageId");

            entity.HasIndex(e => e.ScoreId, "IX_UserLanguages_ScoreId");

            entity.HasIndex(e => e.UserId, "IX_UserLanguages_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Language).WithMany(p => p.UserLanguages).HasForeignKey(d => d.LanguageId);

            entity.HasOne(d => d.Score).WithMany(p => p.UserLanguages).HasForeignKey(d => d.ScoreId);

            entity.HasOne(d => d.User).WithMany(p => p.UserLanguages).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserOtp>(entity =>
        {
            entity.ToTable("UserOTPs");

            entity.HasIndex(e => e.UserId, "IX_UserOTPs_UserId");

            entity.Property(e => e.Otp).HasColumnName("OTP");

            entity.HasOne(d => d.User).WithMany(p => p.UserOtps).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserPaymentCard>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_UserPaymentCards_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.UserPaymentCards).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserProject>(entity =>
        {
            entity.HasIndex(e => e.JobSeekerId, "IX_UserProjects_JobSeekerId");

            entity.HasIndex(e => e.ProjectId, "IX_UserProjects_ProjectId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.JobSeeker).WithMany(p => p.UserProjects).HasForeignKey(d => d.JobSeekerId);

            entity.HasOne(d => d.Project).WithMany(p => p.UserProjects).HasForeignKey(d => d.ProjectId);
        });

        modelBuilder.Entity<UserSetting>(entity =>
        {
            entity.HasIndex(e => e.AppSettingId, "IX_UserSettings_AppSettingId");

            entity.HasIndex(e => e.UserId, "IX_UserSettings_UserId");

            entity.HasOne(d => d.AppSetting).WithMany(p => p.UserSettings).HasForeignKey(d => d.AppSettingId);

            entity.HasOne(d => d.User).WithMany(p => p.UserSettings).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserSkill>(entity =>
        {
            entity.ToTable("UserSkill");

            entity.HasIndex(e => e.SkillId, "IX_UserSkill_SkillId");

            entity.HasIndex(e => e.UserId, "IX_UserSkill_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Skill).WithMany(p => p.UserSkills).HasForeignKey(d => d.SkillId);

            entity.HasOne(d => d.User).WithMany(p => p.UserSkills).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserTrainingCourse>(entity =>
        {
            entity.HasIndex(e => e.AgencyId, "IX_UserTrainingCourses_AgencyId");

            entity.HasIndex(e => e.CourseId, "IX_UserTrainingCourses_CourseId");

            entity.HasIndex(e => e.IndustryId, "IX_UserTrainingCourses_IndustryId");

            entity.HasIndex(e => e.TrainingProfessionId, "IX_UserTrainingCourses_TrainingProfessionId");

            entity.HasIndex(e => e.TraningModeId, "IX_UserTrainingCourses_TraningModeId");

            entity.HasIndex(e => e.UserId, "IX_UserTrainingCourses_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.Agency).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.AgencyId);

            entity.HasOne(d => d.Course).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.CourseId);

            entity.HasOne(d => d.Industry).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.IndustryId);

            entity.HasOne(d => d.TrainingProfession).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.TrainingProfessionId);

            entity.HasOne(d => d.TraningMode).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.TraningModeId);

            entity.HasOne(d => d.User).WithMany(p => p.UserTrainingCourses).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserWorkPreference>(entity =>
        {
            entity.ToTable("UserWorkPreference");

            entity.HasIndex(e => e.JobTitleId, "IX_UserWorkPreference_JobTitleId");

            entity.HasIndex(e => e.UserId, "IX_UserWorkPreference_UserId");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.UserWorkPreferences).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.User).WithMany(p => p.UserWorkPreferences).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserWorkPreference1>(entity =>
        {
            entity.ToTable("UserWorkPreferences");

            entity.HasIndex(e => e.CurrencyCountryId, "IX_UserWorkPreferences_CurrencyCountryId");

            entity.HasIndex(e => e.UserId, "IX_UserWorkPreferences_UserId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.CurrencyCountry).WithMany(p => p.UserWorkPreference1s).HasForeignKey(d => d.CurrencyCountryId);

            entity.HasOne(d => d.User).WithMany(p => p.UserWorkPreference1s).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserWorkPreferenceJobLevel>(entity =>
        {
            entity.HasIndex(e => e.UserWorkPreferenceId, "IX_UserWorkPreferenceJobLevels_UserWorkPreferenceId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.UserWorkPreference).WithMany(p => p.UserWorkPreferenceJobLevels).HasForeignKey(d => d.UserWorkPreferenceId);
        });

        modelBuilder.Entity<UserWorkPreferenceJobTitle>(entity =>
        {
            entity.HasIndex(e => e.JobTitleId, "IX_UserWorkPreferenceJobTitles_JobTitleId");

            entity.HasIndex(e => e.UserWorkPreferenceId, "IX_UserWorkPreferenceJobTitles_UserWorkPreferenceId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.JobTitle).WithMany(p => p.UserWorkPreferenceJobTitles).HasForeignKey(d => d.JobTitleId);

            entity.HasOne(d => d.UserWorkPreference).WithMany(p => p.UserWorkPreferenceJobTitles).HasForeignKey(d => d.UserWorkPreferenceId);
        });

        modelBuilder.Entity<UserWorkPreferenceLocation>(entity =>
        {
            entity.HasIndex(e => e.UserWorkPreferenceId, "IX_UserWorkPreferenceLocations_UserWorkPreferenceId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.UserWorkPreference).WithMany(p => p.UserWorkPreferenceLocations).HasForeignKey(d => d.UserWorkPreferenceId);
        });

        modelBuilder.Entity<UserWorkPreferenceWorkType>(entity =>
        {
            entity.HasIndex(e => e.UserWorkPreferenceId, "IX_UserWorkPreferenceWorkTypes_UserWorkPreferenceId");

            entity.Property(e => e.IsFromCv).HasColumnName("IsFromCV");

            entity.HasOne(d => d.UserWorkPreference).WithMany(p => p.UserWorkPreferenceWorkTypes).HasForeignKey(d => d.UserWorkPreferenceId);
        });

        modelBuilder.Entity<UserWorkType>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_UserWorkTypes_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.UserWorkTypes).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<VisaStatus>(entity =>
        {
            entity.ToTable("VisaStatus");
        });

        modelBuilder.Entity<WorkLocation>(entity =>
        {
            entity.ToTable("WorkLocation");

            entity.HasIndex(e => e.UserWorkPreferenceId, "IX_WorkLocation_UserWorkPreferenceId");

            entity.HasOne(d => d.UserWorkPreference).WithMany(p => p.WorkLocations).HasForeignKey(d => d.UserWorkPreferenceId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
