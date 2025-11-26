namespace Dotnet20Blazor.Models;

public class ApiResponse<T> {
  public int Status { get; set; }
  public string Message { get; set; } = string.Empty;
  public T? Data { get; set; }
  public MetaData? Meta { get; set; }
}

public class MetaData {
  public int Page { get; set; }
  public int PageSize { get; set; }
  public int Total { get; set; }
  public int TotalPage { get; set; }
}