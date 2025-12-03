using System.Text.Json.Serialization;
using Dotnet20Blazor.Utils;

namespace Dotnet20Blazor.Models;

public class OrderDto {
  public string Id { get; set; } = string.Empty;
  public string CustomerId { get; set; } = string.Empty;
  public string CustomerName { get; set; } = string.Empty;
  public string? PromoCode { get; set; }
  public string UserId { get; set; } = string.Empty;
  public DateTime OrderDate { get; set; }
  public string Status { get; set; } = "Pending";


  [JsonConverter(typeof(StringDecimalConverter))]
  public decimal TotalPrice { get; set; }

  [JsonConverter(typeof(StringDecimalConverter))]
  public decimal TotalAmount { get; set; }

  [JsonConverter(typeof(StringDecimalConverter))]
  public decimal DiscountAmount { get; set; }

  public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto {
  public string Id { get; set; } = string.Empty;
  public string ProductId { get; set; } = string.Empty;
  public string ProductName { get; set; } = string.Empty;
  public string Url { get; set; } = string.Empty;
  public int Quantity { get; set; }

  [JsonConverter(typeof(StringDecimalConverter))]
  public decimal Price { get; set; }

  [JsonConverter(typeof(StringDecimalConverter))]
  public decimal Subtotal { get; set; }
}