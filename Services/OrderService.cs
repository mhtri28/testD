using Dotnet20Blazor.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace Dotnet20Blazor.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetCurrentOrders();

    Task<ApiResponse<List<OrderDto>>> GetAllOrders(int page, int pageSize, string customerName = "",
      string status = "All", DateTime? fromDate = null, DateTime? toDate = null, string paymentMethod = "All");

    Task<OrderDto?> GetOrderById(string id);
    Task<ApiResponse<OrderDto>> CreateOrder(CreateOrderRequest request);
    Task<ApiResponse<string>> CreatePayment(PaymentCreateDto request);
    Task<string> ApplyPromotion(string id, string promoCode);
    Task<string> RemovePromotion(string id);
    Task<string> MarkAsPaid(string id);
    Task<string> CancelOrder(string id);
    Task<ApiResponse<List<OrderDto>>> GetOrderHistory(int page, int pageSize,string status = "");
}

public class OrderService : IOrderService
{
    private readonly HttpClient _http;

    public OrderService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<OrderDto>> GetCurrentOrders()
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<OrderWrapper>>(
            "order/get-order-current",
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        //Console.WriteLine("Orders count: " + res?.Data?.Orders.Count);
        return res?.Data?.Orders ?? new List<OrderDto>();
    }


    public async Task<ApiResponse<List<OrderDto>>> GetAllOrders(int page, int pageSize, string customerName = "",
      string status = "All", DateTime? fromDate = null, DateTime? toDate = null, string paymentMethod = "All")
    {
        var query = new List<string> {
      $"page={page}",
      $"pageSize={pageSize}",
      $"status={status}"
    };

        if (!string.IsNullOrEmpty(customerName))
        {
            query.Add($"customerName={customerName}");
        }

        if (paymentMethod != "All")
        {
            query.Add($"paymentMethod={paymentMethod}");
        }

        if (fromDate.HasValue)
        {
            query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
        }

        if (toDate.HasValue)
        {
            query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
        }

        var url = $"order?{string.Join("&", query)}";
        var response = await _http.GetFromJsonAsync<ApiResponse<List<OrderDto>>>(url);
        return response ?? new ApiResponse<List<OrderDto>>();
    }

    public async Task<OrderDto?> GetOrderById(string id)
    {
        var res = await _http.GetFromJsonAsync<ApiResponse<OrderDto>>($"order/{id}");
        return res?.Data;
    }

    public async Task<ApiResponse<OrderDto>> CreateOrder(CreateOrderRequest request)
    {
        var res = await _http.PostAsJsonAsync("order", request);
        return await res.Content.ReadFromJsonAsync<ApiResponse<OrderDto>>()
               ?? new ApiResponse<OrderDto> { Status = 400, Message = "Lỗi parse response" };
    }

    public async Task<ApiResponse<string>> CreatePayment(PaymentCreateDto request)
    {
        var res = await _http.PutAsJsonAsync($"order/{request.OrderId}/pay/{request.PaymentMethod}", request);

        if (res.IsSuccessStatusCode)
        {
            var result = await res.Content.ReadFromJsonAsync<ApiResponse<string>>();
            return result ?? new ApiResponse<string>();
        }

        var error = await res.Content.ReadAsStringAsync();
        throw new Exception($"Lỗi thanh toán: {error}");
    }

    public async Task<string> ApplyPromotion(string id, string promoCode)
    {
        var res = await _http.PutAsJsonAsync($"order/{id}/apply-promotion", new { promoCode });
        return res.IsSuccessStatusCode ? "Áp dụng mã thành công" : "Lỗi áp dụng mã";
    }

    public async Task<string> RemovePromotion(string id)
    {
        var res = await _http.PutAsync($"order/{id}/remove-promotion", null);
        return res.IsSuccessStatusCode ? "Xóa mã thành công" : "Lỗi xóa mã";
    }

    public async Task<string> MarkAsPaid(string id)
    {
        var res = await _http.PutAsync($"order/{id}/mark-as-Paid", null);
        return res.IsSuccessStatusCode ? "Đã đánh dấu thanh toán" : "Lỗi";
    }

    public async Task<string> CancelOrder(string id)
    {
        var res = await _http.PutAsync($"order/{id}/cancel", null);
        return res.IsSuccessStatusCode ? "Đã hủy đơn hàng" : "Lỗi";
    }

    private class OrderWrapper
    {
        public List<OrderDto> Orders { get; set; } = new(); // có setter
    }
    
    public async Task<ApiResponse<List<OrderDto>>> GetOrderHistory(int page, int pageSize, string status = "")
    {
        var query = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}"
        };

        if (!string.IsNullOrEmpty(status))
        {
            query.Add($"status={status}");
        }

        var url = $"order/history?{string.Join("&", query)}";
        var response = await _http.GetFromJsonAsync<ApiResponse<List<OrderDto>>>(url);
        return response ?? new ApiResponse<List<OrderDto>>();
    }
}