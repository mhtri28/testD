using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class CategoryDto {
  public string Id { get; set; } = Guid.NewGuid().ToString();

  [Required(ErrorMessage = "Tên danh mục là bắt buộc.")]
  public string CategoryName { get; set; } = string.Empty;
}