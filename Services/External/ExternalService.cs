using BlazorDotNet.Shared.Api;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace BlazorDotNet.Services.External
{

    public class ExternalService : IExternalService
    {
        private readonly HttpClient _http;

        public ExternalService(HttpClient http)
        {
            _http = http;
        }

        public async Task<(string Url, string? Message)> UploadImage(IBrowserFile file)
        {
            using var content = new MultipartFormDataContent();

            var stream = file.OpenReadStream(maxAllowedSize: 10_000_000);
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "Image", file.Name);

            var response = await _http.PostAsync("/external/image", content);
            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadFromJsonAsync<DataResponse<string>>();

            return (payload?.Data ?? "", payload?.Message);
        }
    }
}
