using System.Net.Http.Json;
using System.Text.Json;
using System.Web;
using BlazorDotNet.Shared.Api;

namespace BlazorDotNet.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiClient(HttpClient http)
        {
            _http = http;
        }

        private string BuildUrl(string url, IDictionary<string, string?>? query = null)
        {
            if (query == null || query.Count == 0) return url;
            var qb = HttpUtility.ParseQueryString(string.Empty);
            foreach (var kv in query)
            {
                if (kv.Value != null) qb[kv.Key] = kv.Value;
            }
            var qs = qb.ToString();
            return string.IsNullOrWhiteSpace(qs) ? url : $"{url}?{qs}";
        }

        public async Task<T?> GetAsync<T>(string url, IDictionary<string, string?>? query = null)
        {
            var fullUrl = BuildUrl(url, query);
            var resp = await _http.GetAsync(fullUrl);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        public async Task<T?> PostAsync<TRequest, T>(string url, TRequest body)
        {
            var resp = await _http.PostAsJsonAsync(url, body, _jsonOptions);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        public async Task<T?> PostAsync<T>(string url)
        {
            var resp = await _http.PostAsync(url, null);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        public async Task<T?> PutAsync<TRequest, T>(string url, TRequest body)
        {
            var resp = await _http.PutAsJsonAsync(url, body, _jsonOptions);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        public async Task<T?> PutAsync<T>(string url)
        {
            var resp = await _http.PutAsync(url, null);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        public async Task<T?> DeleteAsync<T>(string url)
        {
            var resp = await _http.DeleteAsync(url);
            resp.EnsureSuccessStatusCode();
            return await DeserializeResponse<T>(resp);
        }

        private async Task<T?> DeserializeResponse<T>(HttpResponseMessage resp)
        {
            if (resp.Content == null) return default;
            var str = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(str)) return default;
            return JsonSerializer.Deserialize<T>(str, _jsonOptions);
        }

        public static string ExtractMessage(ApiResponseBase? response, string defaultMessage)
            => response?.Message ?? defaultMessage;
    }
}
