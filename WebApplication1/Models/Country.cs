using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Country
{
    public int Id { get; set; }

    public string? NameAr { get; set; }

    public string? NameEn { get; set; }

    public string? Code { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public string? Image { get; set; }

    public string? PhoneHint { get; set; }

    public int PhoneLength { get; set; }

    public string? NationalityAr { get; set; }

    public string? NationalityEn { get; set; }

    public bool? IsLogin { get; set; }

    public string? CurrencyAr { get; set; }

    public string? CurrencyEn { get; set; }

    public int? UserCareerInterestId { get; set; }

    public bool DynamicRecruiterVerification { get; set; }

    public bool IsDefaultCurrency { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual ICollection<CountryPaymentAgency> CountryPaymentAgencies { get; set; } = new List<CountryPaymentAgency>();

    public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

    public virtual ICollection<JobSeekerInfo> JobSeekerInfos { get; set; } = new List<JobSeekerInfo>();

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    public virtual ICollection<OrgDocument> OrgDocuments { get; set; } = new List<OrgDocument>();

    public virtual ICollection<OrgInfo> OrgInfos { get; set; } = new List<OrgInfo>();

    public virtual ICollection<PackagePrice> PackagePrices { get; set; } = new List<PackagePrice>();

    public virtual ICollection<Package> Packages { get; set; } = new List<Package>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<RecruiterGeneralInformation> RecruiterGeneralInformations { get; set; } = new List<RecruiterGeneralInformation>();

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    public virtual UserCareerInterest? UserCareerInterest { get; set; }

    public virtual ICollection<User> UserCountries { get; set; } = new List<User>();

    public virtual ICollection<UserDiploma> UserDiplomas { get; set; } = new List<UserDiploma>();

    public virtual ICollection<UserExperience> UserExperiences { get; set; } = new List<UserExperience>();

    public virtual ICollection<User> UserLoginCountries { get; set; } = new List<User>();

    public virtual ICollection<UserWorkPreference1> UserWorkPreference1s { get; set; } = new List<UserWorkPreference1>();
}
