using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Supplier;

namespace BlazorDotNet.Services.Supplier
{
    public class SupplierService : ISupplierService
    {
        private readonly ApiClient _api;

        public SupplierService(ApiClient api)
        {
            _api = api;
        }

        public async Task<PaginatedResponse<SupplierDto>> GetAllSuppliers(int? page, int? pageSize, string? search)
        {
            var resp = await _api.GetAsync<PaginatedResponse<SupplierDto>>(
                "/supplier",
                new Dictionary<string, string?>
                {
                    ["page"] = page?.ToString(),
                    ["pageSize"] = pageSize?.ToString(),
                    ["search"] = search
                }
            );

            return resp!;
        }

        public async Task<SupplierDto> GetSupplierById(string id)
        {
            var resp = await _api.GetAsync<SupplierDto>($"/supplier/{id}");
            return resp!;
        }

        public async Task<string> CreateSupplier(SupplierFormData dto)
        {
            var resp = await _api.PostAsync<SupplierFormData, ApiResponseBase>("/supplier", dto);
            return resp!.Message ?? "Thêm nhà cung cấp thành công";
        }

        public async Task<string> UpdateSupplier(SupplierFormData dto, string id)
        {
            var resp = await _api.PutAsync<SupplierFormData, ApiResponseBase>($"/supplier/{id}", dto);
            return resp!.Message ?? "Cập nhật nhà cung cấp thành công";
        }

        public async Task<string> DeleteSupplier(string id)
        {
            var resp = await _api.DeleteAsync<ApiResponseBase>($"/supplier/{id}");
            return resp!.Message ?? "Xóa nhà cung cấp thành công";
        }
    }
}
