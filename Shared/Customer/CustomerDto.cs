namespace BlazorDotNet.Shared.Customer;

public record CustomerDto
(
    string? Id,
    string? Name,
    string? Phone,
    string? Email,
    string? Address,
    string? CreatedAt
);
