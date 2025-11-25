using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Product;

namespace BlazorDotNet.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly ApiClient _api;

        public ProductService(ApiClient api)
        {
            _api = api;
        }

        public async Task<PaginatedResponse<ProductDto>> GetProducts(ProductQuery query)
        {
            var resp = await _api.GetAsync<PaginatedResponse<ProductDto>>(
                "/product",
                new Dictionary<string, string?>
                {
                    ["page"] = query.Page?.ToString(),
                    ["pageSize"] = query.PageSize?.ToString(),
                    ["searchTerm"] = query.SearchTerm,
                    ["categoryId"] = query.CategoryId
                }
            );

            return resp!;
        }

        public async Task<string> CreateProduct(ProductFormData dto)
        {
            var resp = await _api.PostAsync<ProductFormData, ApiResponseBase>("/product", dto);
            return resp?.Message ?? "Thêm sản phẩm thành công";
        }

        public async Task<string> UpdateProduct(string id, ProductFormData dto)
        {
            var resp = await _api.PutAsync<ProductFormData, ApiResponseBase>($"/product/{id}", dto);
            return resp?.Message ?? "Cập nhật sản phẩm thành công";
        }
    }
}
