namespace BlazorDotNet.Shared.Logistic;

public record LogisticDataDto
{
    public string Total { get; init; } = "0";
    public string Change { get; init; } = "0";
    public string ChangeType { get; init; } = "";
    public IEnumerable<LogisticDetailItem> DetailData { get; init; }
        = new List<LogisticDetailItem>();

    public LogisticDataDto() { }

    public LogisticDataDto(
        string total,
        string change,
        string changeType,
        IEnumerable<LogisticDetailItem> detailData
    )
    {
        Total = total;
        Change = change;
        ChangeType = changeType;
        DetailData = detailData;
    }
}
