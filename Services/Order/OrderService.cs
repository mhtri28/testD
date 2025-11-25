using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Order;

namespace BlazorDotNet.Services.Order;

public class OrderService : IOrderService
{
    private readonly ApiClient _api;
    public OrderService(ApiClient api) => _api = api;

    public async Task<IEnumerable<OrderDto>> GetCurrentOrdersAsync()
    {
        var resp = await _api.GetAsync<DataResponse<object>>("/order/get-order-current");
        if (resp?.Data is not null)
        {
        }
        return Array.Empty<OrderDto>();
    }

    public async Task<(IEnumerable<OrderDto> Data, Meta? Meta)> GetAllOrdersAsync(Dictionary<string, string?>? query = null)
    {
        var resp = await _api.GetAsync<PaginatedResponse<OrderDto>>("/order", query);
        return (resp?.Data ?? Array.Empty<OrderDto>(), resp?.Meta);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(string id)
    {
        var resp = await _api.GetAsync<DataResponse<OrderDto>>($"/order/{id}");
        return resp?.Data;
    }

    public async Task<(OrderDto? Data, string Message)> CreateOrderAsync(object payload)
    {
        var resp = await _api.PostAsync<object, DataResponse<OrderDto>>("/order", payload);
        var message = ApiClient.ExtractMessage(resp, "Tạo đơn hàng thành công");
        return (resp?.Data, message);
    }

    public async Task<string> ApplyPromotionAsync(string id, string promoCode)
    {
        var resp = await _api.PutAsync<object, DataResponse<OrderDto>>($"/order/{id}/apply-promotion", new { promoCode });
        return ApiClient.ExtractMessage(resp, "Áp dụng mã khuyến mãi thành công");
    }

    public async Task<string> RemovePromotionAsync(string id)
    {
        var resp = await _api.PutAsync<object, DataResponse<OrderDto>>($"/order/{id}/remove-promotion", new { });
        return ApiClient.ExtractMessage(resp, "Xóa mã khuyến mãi thành công");
    }

    public async Task<string> MarkAsPaidAsync(string id)
    {
        var resp = await _api.PutAsync<object, ApiResponseBase>($"/order/{id}/mark-as-paid", new { });
        return ApiClient.ExtractMessage(resp, "Đơn hàng đã được đánh dấu là đã thanh toán");
    }

    public async Task<string> CancelOrderAsync(string id)
    {
        var resp = await _api.PutAsync<object, ApiResponseBase>($"/order/{id}/cancel", new { });
        return ApiClient.ExtractMessage(resp, "Đơn hàng đã bị hủy");
    }

    public async Task<object?> CreatePaymentAsync(object paymentDto)
    {
        if (paymentDto == null) throw new ArgumentNullException(nameof(paymentDto));
        var resp = await _api.PutAsync<object, object>($"/order/{/*orderId*/ ""}/pay/{/*method*/ ""}", paymentDto);
        return resp;
    }
}