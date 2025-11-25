namespace BlazorDotNet.Shared.Api;

public record Meta
(
    int Page,
    int PageSize,
    int Total,
    int TotalPage
);