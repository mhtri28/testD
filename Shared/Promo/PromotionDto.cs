namespace BlazorDotNet.Shared.Promo;

public record PromotionDto
(
    Guid Id,
    string PromoCode,
    string Description,
    DiscountType DiscountType,
    double DiscountValue,
    DateTime StartDate,
    DateTime EndDate,
    double MinOrderAmount,
    int UsageLimit,
    int? UsedCount,
    string? Status
);