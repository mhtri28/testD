namespace BlazorDotNet.Shared.Product;

public record ProductDto
(
    string Id,
    string CategoryId,
    string SupplierId,
    string ProductName,
    string Url,
    string Barcode,
    decimal Price,
    string Unit,
    string CreatedAt
);
