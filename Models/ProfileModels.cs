using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class UpdateProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}


public class ChangePasswordRequest {
  [Required(ErrorMessage = "Vui lòng nhập mật khẩu cũ.")]
  public string OldPassword { get; set; } = string.Empty;

  [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
  [MinLength(8, ErrorMessage = "Mật khẩu mới phải có ít nhất 8 ký tự.")]
  [MaxLength(32, ErrorMessage = "Mật khẩu mới chỉ được tối đa 32 ký tự.")]
  [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
    ErrorMessage = "Mật khẩu phải chứa ít nhất 1 chữ hoa, 1 chữ thường, 1 số và 1 ký tự đặc biệt.")]
  public string NewPassword { get; set; } = string.Empty;

  [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
  [Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
  public string ConfirmPassword { get; set; } = string.Empty;
}