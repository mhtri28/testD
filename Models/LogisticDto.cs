using Dotnet20Blazor.Utils;
using System.Text.Json.Serialization;

namespace Dotnet20Blazor.Models;

public class LogisticDataDto
{
    public string Total { get; set; } = "0";
    public string Change { get; set; } = "0%";
    public string ChangeType { get; set; } = "neutral";
    public List<LogisticDetailItem> DetailData { get; set; } = new();
}

public class LogisticDetailItem
{
    public string Name { get; set; } = string.Empty;

    [JsonConverter(typeof(StringDecimalConverter))]
    public decimal Value { get; set; }
}

public class RevenueMonthItem
{
    public string Name { get; set; } = string.Empty;

    [JsonConverter(typeof(StringDecimalConverter))]
    public decimal Revenue { get; set; }
}