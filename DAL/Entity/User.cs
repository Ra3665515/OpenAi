using System;
using System.Collections.Generic;
using System.Text;
using static Azure.Core.HttpHeader;

namespace DAL.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int Type { get; set; }
        public int? CityId { get; set; }
        public int? ParentId { get; set; }
        public int CompanyType { get; set; }
        public string? AvatarImg { get; set; }
        public bool? IsPublished { get; set; }
        public float CompletionPercent { get; set; }
        public bool? EmailVerified { get; set; }
        public bool? HideMyName { get; set; }
        public bool? HideMyCompanyName { get; set; }
        public bool? Deleted { get; set; }
        public int ApproveStatus { get; set; }

        public int? CompletedProgress { get; set; }
        public DateTime? CompletionDate { get; set; }
        public DateTime? LastMonthlyCompletionDate { get; set; }
        public DateTime? JobAlertSetupPromptDate { get; set; }
        public DateTime? ApplicationEncouragementDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool? PhoneVerified { get; set; }
        public bool? IsLogout { get; set; }
        public int? AuthType { get; set; }
        public string? BulkInsertKey { get; set; }
        public string RecordHupSpotId { get; set; }
        public int RegisterType { get; set; } = 2;
        public DateTime LastActivityOn { get; set; }
        public DateTime LastUpdatedProfileOn { get; set; }
        public DateTime? LastUpdatedProfileSentMail { get; set; }
        public bool IsStudent { get; set; }

        public string? Summary { get; set; }
        public int? LoginCountryId { get; set; }
        public string HubSpotId { get; set; }
        public int? CountryId { get; set; }
    }
}
