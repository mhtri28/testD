using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface IProductService {
  Task<ApiResponse<List<ProductDto>>> GetProducts(int page, int pageSize, string searchTerm = "",
    string categoryId = "", decimal? minPrice = null, decimal? maxPrice = null, string unit = "");

  Task<string> CreateProduct(ProductDto product);
  Task<string> UpdateProduct(ProductDto product);
  Task<string> DeleteProduct(string id);
}

public class ProductService : IProductService {
  private readonly HttpClient _http;

  public ProductService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<ProductDto>>> GetProducts(int page, int pageSize, string searchTerm = "",
    string categoryId = "", decimal? minPrice = null, decimal? maxPrice = null, string unit = "") {
    var url = $"product?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&searchTerm={searchTerm}";
    }

    if (!string.IsNullOrEmpty(categoryId) && categoryId != "All") {
      url += $"&categoryId={categoryId}";
    }

    if (minPrice.HasValue) {
      url += $"&minPrice={minPrice.Value}";
    }

    if (maxPrice.HasValue) {
      url += $"&maxPrice={maxPrice.Value}";
    }

    if (!string.IsNullOrEmpty(unit)) {
      url += $"&unit={unit}";
    }

    var response = await _http.GetFromJsonAsync<ApiResponse<List<ProductDto>>>(url);
    return response ?? new ApiResponse<List<ProductDto>>();
  }

  public async Task<string> CreateProduct(ProductDto product) {
    var response = await _http.PostAsJsonAsync("product", product);
    return response.IsSuccessStatusCode ? "Thêm thành công" : "Lỗi thêm mới";
  }

  public async Task<string> UpdateProduct(ProductDto product) {
    var response = await _http.PutAsJsonAsync($"product/{product.Id}", product);
    return response.IsSuccessStatusCode ? "Cập nhật thành công" : "Lỗi cập nhật";
  }

  public async Task<string> DeleteProduct(string id) {
    var response = await _http.DeleteAsync($"product/{id}");
    return response.IsSuccessStatusCode ? "Xóa thành công" : "Lỗi xóa";
  }
}