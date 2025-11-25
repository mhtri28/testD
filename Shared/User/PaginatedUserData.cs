namespace BlazorDotNet.Shared.User;

public record PaginatedUserData
(
    int PageNumber,
    int PageSize,
    int TotalCount,
    int TotalPages,
    IEnumerable<UserDto> Items
);