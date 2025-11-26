using System.Net.Http.Json;
using Dotnet20Blazor.Models;

namespace Dotnet20Blazor.Services;

public interface ILogisticService {
  Task<LogisticDataDto> GetCustomerLogistics();
  Task<LogisticDataDto> GetOrderLogistics();
  Task<LogisticDataDto> GetRevenueLogistics();
  Task<List<LogisticDetailItem>> GetOrderStatusLogistics();
  Task<List<RevenueMonthItem>> GetRevenueMonths(int month = 6);
}

public class LogisticService : ILogisticService {
  private readonly HttpClient _http;

  public LogisticService(HttpClient http) {
    _http = http;
  }

  public async Task<LogisticDataDto> GetCustomerLogistics() {
    var res = await _http.GetFromJsonAsync<ApiResponse<LogisticDataDto>>("logistic/logistic-customer");
    return res?.Data ?? new LogisticDataDto();
  }

  public async Task<LogisticDataDto> GetOrderLogistics() {
    var res = await _http.GetFromJsonAsync<ApiResponse<LogisticDataDto>>("logistic/logistic-order");
    return res?.Data ?? new LogisticDataDto();
  }

  public async Task<LogisticDataDto> GetRevenueLogistics() {
    var res = await _http.GetFromJsonAsync<ApiResponse<LogisticDataDto>>("logistic/logistic-revenue");
    return res?.Data ?? new LogisticDataDto();
  }

  public async Task<List<LogisticDetailItem>> GetOrderStatusLogistics() {
    var res = await _http.GetFromJsonAsync<ApiResponse<List<LogisticDetailItem>>>("logistic/logistic-order-status");
    return res?.Data ?? new List<LogisticDetailItem>();
  }

  public async Task<List<RevenueMonthItem>> GetRevenueMonths(int month = 6) {
    try {
      var res = await _http.GetFromJsonAsync<ApiResponse<RevenueWrapper>>(
        $"logistic/logistic-revenue-month?month={month}");
      return res?.Data?.Data ?? new List<RevenueMonthItem>();
    } catch {
      return new List<RevenueMonthItem>();
    }
  }

  private class RevenueWrapper {
    public List<RevenueMonthItem> Data { get; } = new();
  }
}