namespace BlazorDotNet.Shared.Logistic;

public record LogisticDetailItem
{
    public string Name { get; init; } = "";
    public double Value { get; init; }

    public LogisticDetailItem() {}

    public LogisticDetailItem(string name, double value)
    {
        Name = name;
        Value = value;
    }
}
