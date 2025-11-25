namespace BlazorDotNet.Shared.User;

public record UserFormData
(
    string UserName,
    string FullName,
    RoleType Role
);
