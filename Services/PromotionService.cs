using System.Net.Http.Json;
using System.Text.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface IPromotionService {
  Task<ApiResponse<List<PromotionDto>>> GetPromotions(int page, int pageSize, string searchTerm = "",
    string statusFilter = "", string discountTypeFilter = "");

  Task CreatePromotion(PromotionDto promotion);
  Task UpdatePromotion(PromotionDto promotion);
  Task<string> DeletePromotion(string id);
}

public class PromotionService : IPromotionService {
  private readonly HttpClient _http;

  public PromotionService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<PromotionDto>>> GetPromotions(int page, int pageSize, string searchTerm = "",
    string statusFilter = "", string discountTypeFilter = "") {
    var url = $"promotion?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&searchTerm={searchTerm}";
    }

    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
      url += $"&status={statusFilter}";

    if (!string.IsNullOrWhiteSpace(discountTypeFilter) && discountTypeFilter != "All")
      url += $"&discountType={discountTypeFilter}";

    var response = await _http.GetFromJsonAsync<ApiResponse<List<PromotionDto>>>(url);
    return response ?? new ApiResponse<List<PromotionDto>>();
  }

  public async Task CreatePromotion(PromotionDto promotion) {
    var response = await _http.PostAsJsonAsync("promotion", promotion);
    if (!response.IsSuccessStatusCode) {
      await ThrowApiException(response);
    }
  }

  public async Task UpdatePromotion(PromotionDto promotion) {
    var response = await _http.PutAsJsonAsync($"promotion/{promotion.Id}", promotion);
    if (!response.IsSuccessStatusCode) {
      await ThrowApiException(response);
    }
  }

  public async Task<string> DeletePromotion(string id)
  {
    var response = await _http.DeleteAsync($"promotion/{id}");

    if (response.IsSuccessStatusCode)
      return "Xóa mã khuyến mãi thành công";

    var content = await response.Content.ReadAsStringAsync();

    try
    {
      var json = JsonDocument.Parse(content);

      if (json.RootElement.TryGetProperty("error", out var error))
        return error.GetString()!;
    }
    catch { }

    return "Xóa mã khuyến mãi thất bại";
  }
  
  private async Task ThrowApiException(HttpResponseMessage response) {
    var errorContent = await response.Content.ReadAsStringAsync();
    
    try {
      // Parse JSON error response
      var errorJson = JsonDocument.Parse(errorContent);
      var root = errorJson.RootElement;
      
      // Lấy error message
      if (root.TryGetProperty("error", out var errorProp)) {
        var mainError = errorProp.GetString();
        
        // Nếu có details, ghép thêm validation errors
        if (root.TryGetProperty("details", out var detailsProp)) {
          var validationErrors = new List<string>();
          
          foreach (var field in detailsProp.EnumerateObject()) {
            if (field.Value.ValueKind == JsonValueKind.Array) {
              foreach (var error in field.Value.EnumerateArray()) {
                validationErrors.Add(error.GetString() ?? "");
              }
            }
          }
          
          if (validationErrors.Any()) {
            mainError += "\n" + string.Join("\n", validationErrors);
          }
        }
        
        throw new Exception(mainError);
      }
      
      // Fallback nếu không có trường "error"
      throw new Exception($"Lỗi {(int)response.StatusCode}: {errorContent}");
    }
    catch (JsonException) {
      // Nếu không parse được JSON, trả về raw content
      throw new Exception($"Lỗi {(int)response.StatusCode}: {errorContent}");
    }
  }
}