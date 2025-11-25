namespace BlazorDotNet.Shared.Product;

public record ProductFormData
(
    string CategoryId,
    string SupplierId,
    string ProductName,
    string Url,
    decimal Price,
    string Unit,
    string Barcode
);
