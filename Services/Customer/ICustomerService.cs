using BlazorDotNet.Shared.Customer;
using BlazorDotNet.Shared.Api;

namespace BlazorDotNet.Services.Customer
{
    public interface ICustomerService
    {
        Task<(IEnumerable<CustomerDto> Data, Meta? Meta)> GetAllCustomersAsync(int? page = null, int? pageSize = null);
        Task<CustomerDto?> GetCustomerByIdAsync(string id);
        Task<string> CreateCustomerAsync(CustomerDto create);
        Task<string> UpdateCustomerAsync(CustomerDto update);
        Task<string> DeleteCustomerAsync(string id);
    }
}
