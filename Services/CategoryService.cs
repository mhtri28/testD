using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface ICategoryService {
  Task<ApiResponse<List<CategoryDto>>> GetCategories(int page, int pageSize, string searchTerm = "");
  Task<string> CreateCategory(string categoryName);
  Task<string> UpdateCategory(string id, string categoryName);
  Task<string> DeleteCategory(string id);
}

public class CategoryService : ICategoryService {
  private readonly HttpClient _http;

  public CategoryService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<CategoryDto>>> GetCategories(int page, int pageSize, string searchTerm = "") {
    var url = $"category?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&searchTerm={searchTerm}";
    }

    var response = await _http.GetFromJsonAsync<ApiResponse<List<CategoryDto>>>(url);
    return response ?? new ApiResponse<List<CategoryDto>>();
  }

  public async Task<string> CreateCategory(string categoryName) {
    var response = await _http.PostAsJsonAsync("category", new { categoryName });
    return response.IsSuccessStatusCode ? "Thành công" : "Lỗi";
  }

  public async Task<string> UpdateCategory(string id, string categoryName) {
    var response = await _http.PutAsJsonAsync($"category/{id}", new { id, categoryName });
    return response.IsSuccessStatusCode ? "Thành công" : "Lỗi";
  }

  public async Task<string> DeleteCategory(string id) {
    var response = await _http.DeleteAsync($"category/{id}");
    return response.IsSuccessStatusCode ? "Thành công" : "Lỗi";
  }
}