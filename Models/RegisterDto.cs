using System.ComponentModel.DataAnnotations;

namespace Dotnet20Blazor.Models
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
        [MinLength(8, ErrorMessage = "Tên đăng nhập tối thiểu 8 kí tự")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [MinLength(8, ErrorMessage = "Mật khẩu tối thiểu 8 kí tự")]
        public string Password { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;


        [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
        [RegularExpression("^0\\d{9}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
