using BlazorDotNet.Shared.Logistic;

namespace BlazorDotNet.Services.Logistic
{
    public interface ILogisticService
    {
        Task<LogisticDataDto> GetCustomerLogistics();
        Task<LogisticDataDto> GetOrderLogistics();
        Task<LogisticDataDto> GetRevenueLogistics();
        Task<IEnumerable<LogisticDetailItem>> GetOrderStatusLogistics();
        Task<IEnumerable<RevenueMonthItem>> GetRevenueMonths(int month);
    }
}