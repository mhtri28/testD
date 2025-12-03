using Dotnet20Blazor.Models;
using Dotnet20Blazor.Services;

namespace Dotnet20Blazor.State;

public class CustomerOrderState {
  private readonly IPromotionService _promotionService;

  public CustomerOrderState(IPromotionService promotionService) {
    _promotionService = promotionService;
  }

  public List<CartItem> CartItems { get; } = new();
  public PromotionDto? AppliedPromotion { get; private set; }
  public CartTotals Totals { get; private set; } = new();
  public CustomerDto? Customer { get; set; }

  public event Action? OnChange;

  public void AddToCart(ProductDto product) {
    var existing = CartItems.FirstOrDefault(x => x.ProductId == product.Id);
    if (existing != null) {
      existing.Quantity++;
    } else {
      CartItems.Add(new CartItem {
        ProductId = product.Id,
        ProductName = product.ProductName,
        Price = product.Price,
        Unit = product.Unit,
        Url = product.Url,
        Quantity = 1,
        Stock = 100
      });
    }

    CalculateTotals();
    NotifyStateChanged();
  }

  public void UpdateQuantity(string productId, int quantity) {
    var item = CartItems.FirstOrDefault(x => x.ProductId == productId);
    if (item != null) {
      if (quantity <= 0) {
        CartItems.Remove(item);
      } else {
        item.Quantity = quantity;
      }

      CalculateTotals();
      NotifyStateChanged();
    }
  }

  public void RemoveItem(string productId) {
    var item = CartItems.FirstOrDefault(x => x.ProductId == productId);
    if (item != null) {
      CartItems.Remove(item);
      CalculateTotals();
      NotifyStateChanged();
    }
  }

  public void ClearCart() {
    CartItems.Clear();
    AppliedPromotion = null;
    CalculateTotals();
    NotifyStateChanged();
  }

  public async Task<string> ApplyPromotion(string promoCode) {
    if (string.IsNullOrWhiteSpace(promoCode)) {
      return "Vui lòng nhập mã.";
    }

    var result = await _promotionService.GetPromotions(1, 100, promoCode);
    var promo = result.Data?.FirstOrDefault(p => p.PromoCode.Equals(promoCode, StringComparison.OrdinalIgnoreCase));

    if (promo == null) {
      return "Mã khuyến mãi không tồn tại.";
    }

    if (promo.Status != "Active") {
      return "Mã khuyến mãi không hoạt động.";
    }

    if (DateTime.Now < promo.StartDate) {
      return "Mã chưa đến ngày áp dụng.";
    }

    if (DateTime.Now > promo.EndDate) {
      return "Mã đã hết hạn.";
    }

    var subTotal = CartItems.Sum(i => i.SubTotal);
    if (subTotal < promo.MinOrderAmount) {
      return $"Đơn hàng tối thiểu phải từ {promo.MinOrderAmount:N0}đ.";
    }

    AppliedPromotion = promo;
    CalculateTotals();
    NotifyStateChanged();
    return "Success";
  }

  public void RemovePromotion() {
    AppliedPromotion = null;
    CalculateTotals();
    NotifyStateChanged();
  }

  private void CalculateTotals() {
    var subTotal = CartItems.Sum(i => i.SubTotal);
    decimal discountAmount = 0;

    if (AppliedPromotion != null) {
      if (subTotal >= AppliedPromotion.MinOrderAmount) {
        if (AppliedPromotion.DiscountType == "Percent") {
          discountAmount = subTotal * (AppliedPromotion.DiscountValue / 100);
        } else {
          discountAmount = Math.Min(AppliedPromotion.DiscountValue, subTotal);
        }
      }
    }

    var totalAfterDiscount = subTotal - discountAmount;
    var taxRate = 0.08m;
    var taxAmount = totalAfterDiscount * taxRate;
    var grandTotal = totalAfterDiscount + taxAmount;

    Totals = new CartTotals {
      SubTotal = subTotal,
      DiscountAmount = discountAmount,
      TaxAmount = taxAmount,
      GrandTotal = grandTotal
    };
  }

  private void NotifyStateChanged() {
    OnChange?.Invoke();
  }
}
