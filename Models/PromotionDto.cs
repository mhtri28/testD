using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class PromotionDto {
  public string Id { get; set; } = Guid.NewGuid().ToString();

  [Required(ErrorMessage = "Mã khuyến mãi là bắt buộc.")]
  [RegularExpression(@"^[A-Z0-9_-]+$", ErrorMessage = "Mã chỉ chứa chữ in hoa, số, gạch ngang/dưới.")]
  public string PromoCode { get; set; } = string.Empty;

  public string Description { get; set; } = string.Empty;

  [Required] public string DiscountType { get; set; } = "Percent";

  [Required]
  [Range(1, double.MaxValue, ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
  public decimal DiscountValue { get; set; }

  [Required] public decimal MinOrderAmount { get; set; }

  [Required]
  [Range(1, int.MaxValue, ErrorMessage = "Giới hạn sử dụng ít nhất là 1.")]
  public int UsageLimit { get; set; }

  public int UsedCount { get; set; }

  [Required] public DateTime StartDate { get; set; } = DateTime.Today;

  [Required] public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

  public string Status { get; set; } = "Active";
}