using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Order;

namespace BlazorDotNet.Services.Order
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetCurrentOrdersAsync();
        Task<(IEnumerable<OrderDto> Data, Meta? Meta)> GetAllOrdersAsync(Dictionary<string, string?>? query = null);
        Task<OrderDto?> GetOrderByIdAsync(string id);
        Task<(OrderDto? Data, string Message)> CreateOrderAsync(object payload);
        Task<string> ApplyPromotionAsync(string id, string promoCode);
        Task<string> RemovePromotionAsync(string id);
        Task<string> MarkAsPaidAsync(string id);
        Task<string> CancelOrderAsync(string id);
        Task<object?> CreatePaymentAsync(object paymentDto);
    }

}
