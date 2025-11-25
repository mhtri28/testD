using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Customer;

namespace BlazorDotNet.Services.Customer
{
    public class CustomerService : ICustomerService
    {
        private readonly ApiClient _api;
        private const string DefaultUpdateMessage = "Cập nhật thành công";
        private const string DefaultDeleteMessage = "Xóa thành công";

        public CustomerService(ApiClient api) => _api = api;

        public async Task<(IEnumerable<CustomerDto> Data, Meta? Meta)> GetAllCustomersAsync(int? page = null, int? pageSize = null)
        {
            var query = new Dictionary<string, string?>();
            if (page.HasValue) query["page"] = page.Value.ToString();
            if (pageSize.HasValue) query["pageSize"] = pageSize.Value.ToString();

            var resp = await _api.GetAsync<PaginatedResponse<CustomerDto>>("/customer", query);
            return (resp?.Data ?? Array.Empty<CustomerDto>(), resp?.Meta);
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(string id)
        {
            var resp = await _api.GetAsync<DataResponse<CustomerDto>>($"/customer/{id}");
            return resp?.Data;
        }

        public async Task<string> CreateCustomerAsync(CustomerDto create)
        {
            var resp = await _api.PostAsync<CustomerDto, DataResponse<CustomerDto>>("/customer", create);
            return ApiClient.ExtractMessage(resp, "Thêm khách hàng thành công");
        }

        public async Task<string> UpdateCustomerAsync(CustomerDto update)
        {
            if (string.IsNullOrWhiteSpace(update.Id)) throw new ArgumentException("Id is required");
            var id = update.Id;
            var body = new
            {
                name = update.Name,
                phone = update.Phone,
                email = update.Email,
                address = update.Address
            };
            var resp = await _api.PutAsync<object, DataResponse<CustomerDto>>($"/customer/{id}", body);
            return ApiClient.ExtractMessage(resp, DefaultUpdateMessage);
        }

        public async Task<string> DeleteCustomerAsync(string id)
        {
            var resp = await _api.DeleteAsync<DataResponse<CustomerDto>>($"/customer/{id}");
            return ApiClient.ExtractMessage(resp, DefaultDeleteMessage);
        }
    }
}