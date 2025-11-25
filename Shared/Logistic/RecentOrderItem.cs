namespace BlazorDotNet.Shared.Logistic;

public record RecentOrderItem
(
    string Id,
    string CustomerName,
    string Total,
    string Status,       
    string Date,
    string PaymentMethod
);