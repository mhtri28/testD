namespace BlazorDotNet.Shared.Auth;
public record TokenDto
(
    TokenResult AccessToken,
    TokenResult RefreshToken
);