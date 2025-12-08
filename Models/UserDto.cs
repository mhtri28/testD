using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models;

public class UserDto
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên tài khoản không được bỏ trống.")]
    [MinLength(8, ErrorMessage = "Tên tài khoản phải có ít nhất 8 ký tự.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được bỏ trống.")]
    [MinLength(8, ErrorMessage = "Họ tên phải có ít nhất 8 ký tự.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    [RegularExpression("Admin|Staff|Customer", ErrorMessage = "Vai trò chỉ được chọn: Admin , Staff ,  Customer.")]
    public string Role { get; set; } = "Staff";

    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public DateTime? CreatedAt { get; set; }
}

public class UserPaginationResult
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public List<UserDto> Items { get; set; } = new();
}