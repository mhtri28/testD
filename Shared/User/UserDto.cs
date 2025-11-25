namespace BlazorDotNet.Shared.User;

public record UserDto
(
    string? Id,
    string? UserName,
    string? FullName,
    RoleType? Role,
    string? CreatedAt
);