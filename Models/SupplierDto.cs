using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class SupplierDto {
  public string Id { get; set; } = Guid.NewGuid().ToString();

  [Required(ErrorMessage = "Tên nhà cung cấp là bắt buộc.")]
  public string Name { get; set; } = string.Empty;

  public string Phone { get; set; } = string.Empty;

  [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
  public string Email { get; set; } = string.Empty;

  public string Address { get; set; } = string.Empty;
}