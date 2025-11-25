using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Promo;

namespace BlazorDotNet.Services.Promo
{
    public class PromotionService : IPromotionService
    {
        private readonly ApiClient _api;

        public PromotionService(ApiClient api)
        {
            _api = api;
        }

        public async Task<PaginatedResponse<PromotionDto>> GetAllPromotions(int? page, int? pageSize, string? search)
        {
            var resp = await _api.GetAsync<PaginatedResponse<PromotionDto>>(
                "/promotion",
                new Dictionary<string, string?>
                {
                    ["page"] = page?.ToString(),
                    ["pageSize"] = pageSize?.ToString(),
                    ["search"] = search
                }
            );

            return resp!;
        }

        public async Task<PromotionDto> GetPromotionById(string id)
        {
            var resp = await _api.GetAsync<PromotionDto>($"/promotion/{id}");
            return resp!;
        }

        public async Task<string> CreatePromotion(PromotionFormData dto)
        {
            var resp = await _api.PostAsync<PromotionFormData, ApiResponseBase>("/promotion", dto);
            return resp?.Message ?? "Thêm khuyến mãi thành công";
        }

        public async Task<string> UpdatePromotion(PromotionFormData dto, string id)
        {
            var resp = await _api.PutAsync<PromotionFormData, ApiResponseBase>($"/promotion/{id}", dto);
            return resp?.Message ?? "Cập nhật khuyến mãi thành công";
        }

        public async Task<string> DeletePromotion(string id)
        {
            var resp = await _api.DeleteAsync<ApiResponseBase>($"/promotion/{id}");
            return resp?.Message ?? "Xóa khuyến mãi thành công";
        }
    }
}
