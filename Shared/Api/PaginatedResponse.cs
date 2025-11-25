namespace BlazorDotNet.Shared.Api;

public record PaginatedResponse<T>
(
    int Status,
    string Message,
    IEnumerable<T> Data,
    Meta Meta
);