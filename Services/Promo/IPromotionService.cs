using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Promo;

namespace BlazorDotNet.Services.Promo
{
    public interface IPromotionService
    {
        Task<PaginatedResponse<PromotionDto>> GetAllPromotions(int? page, int? pageSize, string? search);
        Task<PromotionDto> GetPromotionById(string id);
        Task<string> CreatePromotion(PromotionFormData dto);
        Task<string> UpdatePromotion(PromotionFormData dto, string id);
        Task<string> DeletePromotion(string id);
    }
}
