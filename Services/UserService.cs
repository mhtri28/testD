using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface IUserService {
  Task<ApiResponse<UserPaginationResult>> GetAllUsers(int page, int pageSize, string searchTerm = "");
  Task<string> CreateUser(UserDto user);

  Task<string> UpdateUser(UserDto user);
}

public class UserService : IUserService {
  private readonly HttpClient _http;

  public UserService(HttpClient http) {
    _http = http;
  }

  public async Task<ApiResponse<UserPaginationResult>> GetAllUsers(int page, int pageSize, string searchTerm = "") {
    var url = $"user?PageNumber={page}&PageSize={pageSize}";


    if (!string.IsNullOrEmpty(searchTerm)) {
      url += $"&searchTerm={searchTerm}";
    }

    var response = await _http.GetFromJsonAsync<ApiResponse<UserPaginationResult>>(url);
    return response ?? new ApiResponse<UserPaginationResult>();
  }

  public async Task<string> CreateUser(UserDto user) {
    var payload = new {
      user.UserName,
      user.FullName,
      user.Role
    };
    var response = await _http.PostAsJsonAsync("user", payload);

    if (response.IsSuccessStatusCode) {
      var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
      return result?.Message ?? "Thêm người dùng thành công";
    }

    var error = await response.Content.ReadAsStringAsync();
    throw new Exception($"Lỗi thêm mới: {error}");
  }

  public async Task<string> UpdateUser(UserDto user) {
    var payload = new {
      user.Id,
      user.FullName,
      user.Role
    };
    var response = await _http.PutAsJsonAsync("user", payload);

    if (response.IsSuccessStatusCode) {
      var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
      return result?.Message ?? "Cập nhật thành công";
    }

    var error = await response.Content.ReadAsStringAsync();
    throw new Exception($"Lỗi cập nhật: {error}");
  }
}