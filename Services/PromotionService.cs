using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface IPromotionService {
  Task<ApiResponse<List<PromotionDto>>> GetPromotions(int page, int pageSize, string searchTerm = "",
    string status = "");

  Task<string> CreatePromotion(PromotionDto promotion);
  Task<string> UpdatePromotion(PromotionDto promotion);
  Task<string> DeletePromotion(string id);
}

public class PromotionService : IPromotionService {
  private readonly HttpClient _http;

  public PromotionService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<PromotionDto>>> GetPromotions(int page, int pageSize, string searchTerm = "",
    string status = "") {
    var url = $"promotion?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&search={searchTerm}";
    }

    if (!string.IsNullOrEmpty(status) && status != "All") {
      url += $"&status={status}";
    }

    var response = await _http.GetFromJsonAsync<ApiResponse<List<PromotionDto>>>(url);
    return response ?? new ApiResponse<List<PromotionDto>>();
  }

  public async Task<string> CreatePromotion(PromotionDto promotion) {
    var response = await _http.PostAsJsonAsync("promotion", promotion);
    return response.IsSuccessStatusCode ? "Thêm thành công" : "Lỗi thêm mới";
  }

  public async Task<string> UpdatePromotion(PromotionDto promotion) {
    var response = await _http.PutAsJsonAsync($"promotion/{promotion.Id}", promotion);
    return response.IsSuccessStatusCode ? "Cập nhật thành công" : "Lỗi cập nhật";
  }

  public async Task<string> DeletePromotion(string id) {
    var response = await _http.DeleteAsync($"promotion/{id}");
    return response.IsSuccessStatusCode ? "Xóa thành công" : "Lỗi xóa";
  }
}