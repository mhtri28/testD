using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.User;

namespace BlazorDotNet.Services.User
{
    public interface IUserService
    {
        Task<PaginatedUserData> GetAllUsers(int? page, int? pageSize);
        Task<UserDto> GetUserById(string id);
        Task<string> UpdateUser(UserFormData dto, string id);
        Task<string> CreateUser(UserFormData dto);
    }
}
