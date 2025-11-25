namespace BlazorDotNet.Shared.User;

public record ChangePasswordForm
(
    string OldPassword,
    string NewPassword,
    string ConfirmPassword
);
