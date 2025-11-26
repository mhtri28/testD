using System.Net.Http.Headers;
using System.Net.Http.Json;
using Dotnet20Blazor.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace Dotnet20Blazor.Services;

public interface IExternalService {
  Task<string> UploadImage(IBrowserFile file);
}

public class ExternalService : IExternalService {
  private readonly HttpClient _http;

  public ExternalService(HttpClient http) {
    _http = http;
  }

  public async Task<string> UploadImage(IBrowserFile file) {
    long maxFileSize = 1024 * 1024 * 5;

    using var content = new MultipartFormDataContent();


    var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));
    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);


    content.Add(fileContent, "Image", file.Name);

    var response = await _http.PostAsync("external/image", content);

    if (response.IsSuccessStatusCode) {
      var result = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
      return result?.Data ?? "";
    }

    throw new Exception("Upload ảnh thất bại");
  }
}