using BlazorDotNet.Shared.Auth;
using BlazorDotNet.Shared.User;

namespace BlazorDotNet.Services.Auth
{
    public interface IAuthService
    {
        Task<bool> ChangePasswordAsync(string oldPassword, string newPassword);
        Task<TokenDto?> LoginAsync(string userName, string password);
        Task<UserDto?> GetProfileAsync();
    }
}
