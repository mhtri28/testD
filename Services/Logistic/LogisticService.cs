using BlazorDotNet.Shared.Api;
using BlazorDotNet.Shared.Logistic;

namespace BlazorDotNet.Services.Logistic
{
    public class LogisticService : ILogisticService
    {
        private readonly ApiClient _api;

        public LogisticService(ApiClient api)
        {
            _api = api;
        }

        public async Task<LogisticDataDto> GetCustomerLogistics()
        {
            var resp = await _api.GetAsync<DataResponse<LogisticDataDto>>("/logistic/logistic-customer");
            return resp?.Data ?? new LogisticDataDto();
        }

        public async Task<LogisticDataDto> GetOrderLogistics()
        {
            var resp = await _api.GetAsync<DataResponse<LogisticDataDto>>("/logistic/logistic-order");
            return resp?.Data ?? new LogisticDataDto();
        }

        public async Task<LogisticDataDto> GetRevenueLogistics()
        {
            var resp = await _api.GetAsync<DataResponse<LogisticDataDto>>("/logistic/logistic-revenue");
            return resp?.Data ?? new LogisticDataDto();
        }

        public async Task<IEnumerable<LogisticDetailItem>> GetOrderStatusLogistics()
        {
            var resp = await _api.GetAsync<DataResponse<IEnumerable<LogisticDetailItem>>>(
                "/logistic/logistic-order-status"
            );

            if (resp?.Data != null)
                return resp.Data;

            var pairResp = await _api.GetAsync<
                DataResponse<IEnumerable<KeyValuePair<string, int>>>
            >("/logistic/logistic-order-status");

            if (pairResp?.Data != null)
            {
                return pairResp.Data.Select(kv => new LogisticDetailItem
                {
                    Name = kv.Key,
                    Value = kv.Value
                });
            }

            return Array.Empty<LogisticDetailItem>();
        }

        public async Task<IEnumerable<RevenueMonthItem>> GetRevenueMonths(int month)
        {
            var query = new Dictionary<string, string?>
            {
                ["month"] = month.ToString()
            };

            var resp = await _api.GetAsync<DataResponse<IEnumerable<RevenueMonthItem>>>(
                "/logistic/logistic-revenue-month",
                query
            );

            if (resp?.Data != null)
                return resp.Data;

            var pairResp = await _api.GetAsync<
                DataResponse<IEnumerable<KeyValuePair<string, decimal>>>
            >("/logistic/logistic-revenue-month", query);

            if (pairResp?.Data != null)
            {
                return pairResp.Data.Select(kv => new RevenueMonthItem
                {
                    Name = kv.Key,
                    Revenue = (double)kv.Value 
                });
            }

            return Array.Empty<RevenueMonthItem>();
        }
    }
}
