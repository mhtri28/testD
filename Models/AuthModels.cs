namespace Dotnet20Blazor.Models;

public class LoginRequest
{
  public string UserName { get; set; } = string.Empty;
  public string Password { get; set; } = string.Empty;
}

public class TokenDto
{
  public TokenResult AccessToken { get; set; } = new();
  public TokenResult RefreshToken { get; set; } = new();
  public string? Role { get; set; } = string.Empty;
  public string? ExpiresAt { get; set; } = string.Empty;
}

public class TokenResult
{
  public string Token { get; set; } = string.Empty;
  public string ExpiresAt { get; set; } = string.Empty;
}