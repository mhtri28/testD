using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface ISupplierService {
  Task<ApiResponse<List<SupplierDto>>> GetAllSuppliers(int page, int pageSize, string searchTerm = "",
    string phoneNumber = "", string email = "");
  Task<string> CreateSupplier(SupplierDto supplier);
  Task<string> UpdateSupplier(SupplierDto supplier);
  Task<string> DeleteSupplier(string id);
}

public class SupplierService : ISupplierService {
  private readonly HttpClient _http;

  public SupplierService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<SupplierDto>>> GetAllSuppliers(int page, int pageSize, string searchTerm = "",
    string phoneNumber = "", string email = "") {
    var url = $"supplier?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&search={searchTerm}";
    }

    if (!string.IsNullOrWhiteSpace(phoneNumber))
      url += $"&phoneNumber={phoneNumber}";

    if (!string.IsNullOrWhiteSpace(email))
      url += $"&email={email}";

    var response = await _http.GetFromJsonAsync<ApiResponse<List<SupplierDto>>>(url);
    return response ?? new ApiResponse<List<SupplierDto>>();
  }

  public async Task<string> CreateSupplier(SupplierDto supplier) {
    var response = await _http.PostAsJsonAsync("supplier", supplier);
    return response.IsSuccessStatusCode ? "Thêm thành công" : "Lỗi khi thêm";
  }

  public async Task<string> UpdateSupplier(SupplierDto supplier) {
    var response = await _http.PutAsJsonAsync($"supplier/{supplier.Id}", supplier);
    return response.IsSuccessStatusCode ? "Cập nhật thành công" : "Lỗi cập nhật";
  }

  public async Task<string> DeleteSupplier(string id) {
    var response = await _http.DeleteAsync($"supplier/{id}");
    return response.IsSuccessStatusCode ? "Xóa thành công" : "Lỗi xóa";
  }
}