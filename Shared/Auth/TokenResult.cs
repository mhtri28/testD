namespace BlazorDotNet.Shared.Auth;

public record TokenResult
(
    string Token,
    string ExpiresAt
);
