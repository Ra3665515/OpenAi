using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Subscription
{
    public long Id { get; set; }

    public int PackageId { get; set; }

    public int UserId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public decimal PaidAmount { get; set; }

    public int? PromoCodeId { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ModefiedOn { get; set; }

    public int? ModefiedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? EndTrial { get; set; }

    public bool IsAutoRenew { get; set; }

    public DateTime? StartTrial { get; set; }

    public int Status { get; set; }

    public int? UserPaymentCardId { get; set; }

    public string? PaymentId { get; set; }

    public int CurrencyId { get; set; }

    public int UserType { get; set; }

    public int? PaymentStatus { get; set; }

    public string? MerchantTransactionId { get; set; }

    public int PaymentTermId { get; set; }

    public double DiscountAmount { get; set; }

    public decimal PriceAfterDiscount { get; set; }

    public decimal OriginalPrice { get; set; }

    public string? CheckoutId { get; set; }

    public decimal Fees { get; set; }

    public decimal FeesAmount { get; set; }

    public bool IsPercentagePromocode { get; set; }

    public decimal PriceAfterPromocode { get; set; }

    public decimal PromocodeAmount { get; set; }

    public decimal Tax { get; set; }

    public decimal TaxAmount { get; set; }

    public virtual ICollection<ClientPackageLog> ClientPackageLogs { get; set; } = new List<ClientPackageLog>();

    public virtual Country Currency { get; set; } = null!;

    public virtual ICollection<JobApplicant> JobApplicants { get; set; } = new List<JobApplicant>();

    public virtual Package Package { get; set; } = null!;

    public virtual PaymentTerm PaymentTerm { get; set; } = null!;

    public virtual PromoCode? PromoCode { get; set; }

    public virtual ICollection<SubscriptionSpecification> SubscriptionSpecifications { get; set; } = new List<SubscriptionSpecification>();

    public virtual User User { get; set; } = null!;

    public virtual UserPaymentCard? UserPaymentCard { get; set; }
}
