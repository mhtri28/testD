namespace Dotnet20Blazor.Models;

public class CartItem {
  public string ProductId { get; set; } = string.Empty;
  public string ProductName { get; set; } = string.Empty;
  public decimal Price { get; set; }
  public string Unit { get; set; } = string.Empty;
  public string? Url { get; set; }
  public int Quantity { get; set; } = 1;
  public int Stock { get; set; } = 100;
  public decimal SubTotal => Price * Quantity;
}

public class CartTotals {
  public decimal SubTotal { get; set; }
  public decimal DiscountAmount { get; set; }
  public decimal TaxAmount { get; set; }
  public decimal GrandTotal { get; set; }
}

public class CreateOrderRequest {
  public string CustomerId { get; set; } = string.Empty;
  public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class CreateOrderItemRequest {
  public string ProductId { get; set; } = string.Empty;
  public int Quantity { get; set; }
}

public class PaymentCreateDto {
  public string OrderId { get; set; } = string.Empty;


  public string PaymentMethod { get; set; } = string.Empty;
  public decimal TenderedAmount { get; set; }
  public decimal ChangeDue { get; set; }
}