using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class ProductDto {
  public string Id { get; set; } = Guid.NewGuid().ToString();

  [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
  public string CategoryId { get; set; } = string.Empty;

  [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
  public string SupplierId { get; set; } = string.Empty;

  [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
  public string ProductName { get; set; } = string.Empty;

  public string? Url { get; set; }

  [Required(ErrorMessage = "Giá là bắt buộc.")]
  [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0.")]
  public decimal Price { get; set; }

  [Required(ErrorMessage = "Đơn vị tính là bắt buộc.")]
  public string Unit { get; set; } = string.Empty;

  [Required(ErrorMessage = "Mã vạch là bắt buộc.")]
  public string Barcode { get; set; } = string.Empty;

  [Required(ErrorMessage = "Số lượng là bắt buộc.")]
  [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0.")]
  public int Quantity { get; set; } = 0;

  public DateTime? CreatedAt { get; set; }
}