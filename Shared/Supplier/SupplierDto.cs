namespace BlazorDotNet.Shared.Supplier;

public record SupplierDto
(
    Guid Id,
    string Name,
    string? Phone,
    string? Email,
    string? Address
);
