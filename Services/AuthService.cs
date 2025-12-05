using Blazored.LocalStorage;
using Dotnet20Blazor.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Text.Json;

namespace Dotnet20Blazor.Services;

public interface IAuthService
{
    Task<string> Login(LoginRequest loginRequest);
    Task Logout();
    Task<UserDto?> GetProfile();
    Task<string> ChangePassword(ChangePasswordRequest request);

    Task RegisterCustomerAsync(RegisterDto request);
}

public class AuthService(
  HttpClient http,
  ILocalStorageService localStorage,
  AuthenticationStateProvider authStateProvider)
  : IAuthService
{
    public async Task<string> Login(LoginRequest loginRequest)
    {
        var response = await http.PostAsJsonAsync("auth/login", loginRequest);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Đăng nhập thất bại: Sai tài khoản hoặc mật khẩu");
        }

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<TokenDto>>();

        if (result?.Data != null)
        {
            await localStorage.SetItemAsync("access_token", result.Data.AccessToken.Token);
            await localStorage.SetItemAsync("refresh_token", result.Data.RefreshToken.Token);
            await localStorage.SetItemAsync("role", result.Data.Role ?? "");

            ((CustomAuthStateProvider)authStateProvider).NotifyUserAuthentication(result.Data.AccessToken.Token, result.Data.Role);

            return "Success";
        }

        throw new Exception("Không nhận được dữ liệu token");
    }

    public async Task<UserDto?> GetProfile()
    {
        var response = await http.GetFromJsonAsync<ApiResponse<UserDataWrapper>>("auth/me");
        return response?.Data?.User;
    }

    public async Task Logout()
    {
        await localStorage.RemoveItemAsync("access_token");
        await localStorage.RemoveItemAsync("refresh_token");
        ((CustomAuthStateProvider)authStateProvider).NotifyUserLogout();
    }

    public async Task<string> ChangePassword(ChangePasswordRequest request)
    {
        var response = await http.PostAsJsonAsync("auth/change-password", request);

        if (response.IsSuccessStatusCode)
        {
            return "Đổi mật khẩu thành công";
        }

        var error = await response.Content.ReadAsStringAsync();

        try
        {
            var errObj = JsonSerializer.Deserialize<ApiResponse<object>>(error);
            throw new Exception(errObj?.Message ?? "Đổi mật khẩu thất bại");
        }
        catch
        {
            throw new Exception("Đổi mật khẩu thất bại");
        }
    }

    public async Task RegisterCustomerAsync(RegisterDto request)
    {
        var response = await http.PostAsJsonAsync("auth/register-customer", request);

        // Nếu backend trả lỗi (400, 409, v.v.)
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();

            // Cố gắng parse message từ ApiResponse<null>
            try
            {
                var errorObj = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                throw new Exception(errorObj?.Message ?? "Đăng ký thất bại. Vui lòng thử lại.");
            }
            catch
            {
                throw new Exception("Đăng ký thất bại. Vui lòng kiểm tra thông tin và thử lại.");
            }
        }

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


    }

    private class UserDataWrapper
    {
        public UserDto User { get; set; }
    }
}