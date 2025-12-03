namespace Dotnet20Blazor.Models;

public class OrderCardDto
{
    public Guid Id { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public List<OrderProductDto> Items { get; set; } = new();
}

public class OrderProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
