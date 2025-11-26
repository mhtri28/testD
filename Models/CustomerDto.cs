using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class CustomerDto {
  public string Id { get; set; } = Guid.NewGuid().ToString();

  [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
  public string Name { get; set; } = string.Empty;

  [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
  public string Phone { get; set; } = string.Empty;

  [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
  public string Email { get; set; } = string.Empty;

  public string Address { get; set; } = string.Empty;
  public DateTime? CreatedAt { get; set; }
}