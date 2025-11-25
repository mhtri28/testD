using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Supplier;

namespace BlazorDotNet.Services.Supplier
{
    public interface ISupplierService
    {
        Task<PaginatedResponse<SupplierDto>> GetAllSuppliers(int? page, int? pageSize, string? search);
        Task<SupplierDto> GetSupplierById(string id);
        Task<string> CreateSupplier(SupplierFormData dto);
        Task<string> UpdateSupplier(SupplierFormData dto, string id);
        Task<string> DeleteSupplier(string id);
    }
}
