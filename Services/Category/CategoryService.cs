using BlazorDotNet.Shared.Api;

namespace BlazorDotNet.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly ApiClient _api;
        private const string DefaultUpdateMessage = "Cập nhật nhà cung cấp thành công";
        private const string DefaultDeleteMessage = "Xoá nhà cung cấp thành công";

        public CategoryService(ApiClient api) => _api = api;

        public async Task<(IEnumerable<object> Data, Meta? Meta)> GetCategoriesAsync(int? page = null, int? pageSize = null, string? searchTerm = null)
        {
            var query = new Dictionary<string, string?>();
            if (page.HasValue) query["page"] = page.Value.ToString();
            if (pageSize.HasValue) query["pageSize"] = pageSize.Value.ToString();
            if (!string.IsNullOrWhiteSpace(searchTerm)) query["searchTerm"] = searchTerm;

            var resp = await _api.GetAsync<PaginatedResponse<object>>("/category", query);
            return (resp?.Data ?? Array.Empty<object>(), resp?.Meta);
        }

        public async Task<object?> CreateCategoryAsync(string categoryName)
        {
            var payload = new { categoryName };
            var resp = await _api.PostAsync<object, DataResponse<object>>("/category", payload);
            return resp?.Data;
        }

        public async Task<string> UpdateCategoryAsync(string id, string categoryName)
        {
            var payload = new { id, categoryName };
            var resp = await _api.PutAsync<object, ApiResponseBase>($"/category/{id}", payload);
            return ApiClient.ExtractMessage(resp, DefaultUpdateMessage);
        }

        public async Task<string> DeleteCategoryAsync(string id)
        {
            var resp = await _api.DeleteAsync<ApiResponseBase>($"/category/{id}");
            return ApiClient.ExtractMessage(resp, DefaultDeleteMessage);
        }
    }
}
