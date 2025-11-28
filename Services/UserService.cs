using Dotnet20Blazor.Models;
using System.Net.Http.Json;

namespace Dotnet20Blazor.Services;

public interface IUserService
{
    Task<ApiResponse<UserPaginationResult>> GetUsersPaged(
        int pageNumber,
        int pageSize,
        string queryName = "",
        string queryRole = "");
    Task<string> CreateUser(UserDto user);

    Task<string> UpdateUser(UserDto user);
}

public class UserService : IUserService
{
    private readonly HttpClient _http;

    public UserService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<UserPaginationResult>> GetUsersPaged(
        int pageNumber,
        int pageSize,
        string queryName = "",
        string queryRole = "")
    {
        var url = $"user?PageNumber={pageNumber}&PageSize={pageSize}";

        if (!string.IsNullOrWhiteSpace(queryName))
            url += $"&QueryName={Uri.EscapeDataString(queryName)}";

        if (!string.IsNullOrWhiteSpace(queryRole))
            url += $"&QueryRole={Uri.EscapeDataString(queryRole)}";

        var response = await _http.GetFromJsonAsync<ApiResponse<UserPaginationResult>>(url);
        return response ?? new ApiResponse<UserPaginationResult>();
    }

    public async Task<string> CreateUser(UserDto user)
    {
        var payload = new
        {
            user.UserName,
            user.FullName,
            user.Role
        };
        var response = await _http.PostAsJsonAsync("user", payload);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
            return result?.Message ?? "Thêm người dùng thành công";
        }

        var error = await response.Content.ReadAsStringAsync();
        throw new Exception($"Lỗi thêm mới: {error}");
    }


    public async Task<string> UpdateUser(UserDto user)
    {
        if (string.IsNullOrEmpty(user?.Id))
            throw new ArgumentException("User ID không hợp lệ");

        var payload = new
        {
            user.FullName,
            user.Role
        };

        var response = await _http.PutAsJsonAsync($"user/{user.Id}", payload);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
            return result?.Message ?? "Cập nhật thành công";
        }

        var error = await response.Content.ReadAsStringAsync();
        throw new Exception($"Lỗi cập nhật: {error}");
    }
}