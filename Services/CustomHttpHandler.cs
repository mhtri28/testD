using System.Net;
using System.Net.Http.Headers;
using Blazored.LocalStorage;

namespace Dotnet20Blazor.Services;

public class CustomHttpHandler(ILocalStorageService localStorage) : DelegatingHandler {
  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
    CancellationToken cancellationToken) {
    var token = await localStorage.GetItemAsync<string>("access_token", cancellationToken);

    if (!string.IsNullOrEmpty(token)) {
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    var response = await base.SendAsync(request, cancellationToken);

    if (response.StatusCode == HttpStatusCode.Unauthorized) {
      Console.WriteLine("401 Unauthorized - Token might be expired");
    }

    return response;
  }
}