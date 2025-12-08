using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface ICustomerService {
  Task<ApiResponse<List<CustomerDto>>> GetAllCustomers(int page, int pageSize, string searchTerm = "");
  Task<string> CreateCustomer(CustomerDto customer);
  Task<ApiResponse<string>> UpdateProfile(UpdateProfileRequest request);
  Task<ApiResponse<CustomerDto>> CreateCustomerWithResponse(CustomerDto customer);
  Task<string> UpdateCustomer(CustomerDto customer);
  Task<string> DeleteCustomer(string id);
}

public class CustomerService : ICustomerService {
  private readonly HttpClient _http;

  public CustomerService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<List<CustomerDto>>> GetAllCustomers(int page, int pageSize, string searchTerm = "") {
    var url = $"customer?page={page}&pageSize={pageSize}";
    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&search={searchTerm}";
    }

    var response = await _http.GetFromJsonAsync<ApiResponse<List<CustomerDto>>>(url);
    return response ?? new ApiResponse<List<CustomerDto>>();
  }

  public async Task<string> CreateCustomer(CustomerDto customer) {
    var response = await _http.PostAsJsonAsync("customer", customer);

    if (response.IsSuccessStatusCode) {
      return "Thêm thành công";
    }

    return "Lỗi khi thêm";
  }

  public async Task<ApiResponse<CustomerDto>> CreateCustomerWithResponse(CustomerDto customer) {
    var response = await _http.PostAsJsonAsync("customer", customer);

    if (response.IsSuccessStatusCode) {
      var result = await response.Content.ReadFromJsonAsync<ApiResponse<CustomerDto>>();
      return result ?? new ApiResponse<CustomerDto>();
    }

    return new ApiResponse<CustomerDto> { 
      Status = 400,
      Message = "Lỗi khi thêm khách hàng" 
    };
  }

  public async Task<string> UpdateCustomer(CustomerDto customer) {
    var response = await _http.PutAsJsonAsync($"customer/{customer.Id}", customer);
    if (response.IsSuccessStatusCode) {
      return "Cập nhật thành công";
    }

    return "Lỗi cập nhật";
  }

  public async Task<string> DeleteCustomer(string id) {
    var response = await _http.DeleteAsync($"customer/{id}");
    if (response.IsSuccessStatusCode) {
      return "Xóa thành công";
    }

    return "Lỗi xóa";
  }

  public async Task<ApiResponse<string>> UpdateProfile(UpdateProfileRequest request)
    {
        var response = await _http.PutAsJsonAsync("customer/update-profile", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
            return result ?? new ApiResponse<string>
            {
                Status = 200,
                Message = "Cập nhật thành công"
            };
        }

        var error = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();

        return error ?? new ApiResponse<string>
        {
            Status = 400,
            Message = "Lỗi khi cập nhật hồ sơ"
        };
    }
}