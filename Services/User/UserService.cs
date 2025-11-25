using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.User;

namespace BlazorDotNet.Services.User
{
    public class UserService : IUserService
    {
        private readonly ApiClient _api;

        public UserService(ApiClient api)
        {
            _api = api;
        }

        public async Task<PaginatedUserData> GetAllUsers(int? page, int? pageSize)
        {
            var resp = await _api.GetAsync<PaginatedUserData>(
                "/user",
                new Dictionary<string, string?>
                {
                    ["PageNumber"] = page?.ToString(),
                    ["PageSize"] = pageSize?.ToString()
                }
            );

            return resp!;
        }

        public async Task<UserDto> GetUserById(string id)
        {
            var resp = await _api.GetAsync<UserDto>($"/user/{id}");
            return resp!;
        }

        public async Task<string> UpdateUser(UserFormData dto, string id)
        {
            var resp = await _api.PutAsync<UserFormData, ApiResponseBase>($"/user/{id}", dto);
            return resp?.Message ?? string.Empty;
        }

        public async Task<string> CreateUser(UserFormData dto)
        {
            var resp = await _api.PostAsync<UserFormData, ApiResponseBase>("/user", dto);
            return resp?.Message ?? string.Empty;
        }
    }
}
