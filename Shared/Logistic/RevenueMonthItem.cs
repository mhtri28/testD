namespace BlazorDotNet.Shared.Logistic;

public record RevenueMonthItem
{
    public string Name { get; init; } = "";
    public double Revenue { get; init; }

    public RevenueMonthItem() {}

    public RevenueMonthItem(string name, double revenue)
    {
        Name = name;
        Revenue = revenue;
    }
}
