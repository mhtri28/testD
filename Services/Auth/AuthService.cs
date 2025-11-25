using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Auth;
using BlazorDotNet.Shared.User;

namespace BlazorDotNet.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApiClient _api;

        public AuthService(ApiClient api) => _api = api;

        public async Task<bool> ChangePasswordAsync(string oldPassword, string newPassword)
        {
            var payload = new { oldPassword, newPassword };
            var resp = await _api.PostAsync<object, DataResponse<bool>>("/auth/change-password", payload);
            return resp?.Data ?? false;
        }

        public async Task<TokenDto?> LoginAsync(string userName, string password)
        {
            var resp = await _api.PostAsync<object, DataResponse<TokenDto>>("/auth/login", new { userName, password });
            return resp?.Data;
        }

        public async Task<UserDto?> GetProfileAsync()
        {
            var resp = await _api.GetAsync<DataResponse<UserDto>>("/auth/me");
            return resp?.Data;
        }
    }
}
