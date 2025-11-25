namespace BlazorDotNet.Shared.Order
{
    public record OrderDto
    (
        string Id,
        string CustomerId,
        string CustomerName,
        string? PromoCode,
        string UserId,
        string? PromoId,
        DateTime OrderDate,
        OrderStatus Status,
        double TotalPrice,
        double TotalAmount,
        double DiscountAmount,
        IEnumerable<OrderItem> Items
    );
}