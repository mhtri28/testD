using BlazorDotNet.Shared.Api;

namespace BlazorDotNet.Services.Category
{
    public interface ICategoryService
    {
        Task<(IEnumerable<object> Data, Meta? Meta)> GetCategoriesAsync(int? page = null, int? pageSize = null, string? searchTerm = null);
        Task<object?> CreateCategoryAsync(string categoryName);
        Task<string> UpdateCategoryAsync(string id, string categoryName);
        Task<string> DeleteCategoryAsync(string id);
    }
}
