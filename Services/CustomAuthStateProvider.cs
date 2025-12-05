using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace Dotnet20Blazor.Services;

public class CustomAuthStateProvider(ILocalStorageService localStorage, HttpClient http) : AuthenticationStateProvider
{
  public override async Task<AuthenticationState> GetAuthenticationStateAsync()
  {
    var token = await localStorage.GetItemAsync<string>("access_token");
    var role = await localStorage.GetItemAsync<string>("role");

    var identity = new ClaimsIdentity();
    http.DefaultRequestHeaders.Authorization = null;

    if (!string.IsNullOrEmpty(token))
    {
      try
      {
        var claims = ParseClaimsFromJwt(token).ToList();

        // Thêm role claim nếu có
        if (!string.IsNullOrEmpty(role))
        {
          claims.Add(new Claim(ClaimTypes.Role, role));
        }

        identity = new ClaimsIdentity(claims, "jwt");
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
      }
      catch
      {
        await localStorage.RemoveItemAsync("access_token");
        await localStorage.RemoveItemAsync("role");
        identity = new ClaimsIdentity();
      }
    }

    var user = new ClaimsPrincipal(identity);
    var state = new AuthenticationState(user);

    return state;
  }


  public static IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
  {
    var payload = jwt.Split('.')[1];
    var jsonBytes = ParseBase64WithoutPadding(payload);
    var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
    return keyValuePairs.Select(kvp => new Claim(kvp.Key, kvp.Value.ToString()));
  }

  private static byte[] ParseBase64WithoutPadding(string base64)
  {
    switch (base64.Length % 4)
    {
      case 2: base64 += "=="; break;
      case 3: base64 += "="; break;
    }

    return Convert.FromBase64String(base64);
  }

  public void NotifyUserAuthentication(string token, string? role = null)
  {
    var claims = ParseClaimsFromJwt(token).ToList();

    // Thêm role claim nếu có
    if (!string.IsNullOrEmpty(role))
    {
      claims.Add(new Claim(ClaimTypes.Role, role));
    }

    var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
    var authState = Task.FromResult(new AuthenticationState(authenticatedUser));
    NotifyAuthenticationStateChanged(authState);
  }

  public void NotifyUserLogout()
  {
    var authState = Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
    NotifyAuthenticationStateChanged(authState);
  }
}