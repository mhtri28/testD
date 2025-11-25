namespace BlazorDotNet.Shared.Order;

public record OrderItem
(
    string Id,
    string ProductId,
    string ProductName,
    int Quantity,
    double Price,
    double Subtotal
);