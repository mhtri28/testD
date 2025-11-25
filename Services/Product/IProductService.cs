using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Product;

namespace BlazorDotNet.Services.Product
{
    public interface IProductService
    {
        Task<PaginatedResponse<ProductDto>> GetProducts(ProductQuery query);
        Task<string> CreateProduct(ProductFormData dto);
        Task<string> UpdateProduct(string id, ProductFormData dto);
    }
}
