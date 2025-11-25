namespace BlazorDotNet.Shared.Product;

public record ProductQuery
(
    int? Page,
    int? PageSize,
    string? SearchTerm,
    string? CategoryId
);
