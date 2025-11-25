namespace BlazorDotNet.Shared.Promo;

public record PromotionFormData
(
    string PromoCode,
    string? Description,
    DiscountType DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    int UsageLimit,
    DateTime StartDate,
    DateTime EndDate,
    PromotionStatus Status
);
