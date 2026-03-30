using System.ComponentModel.DataAnnotations;
using GymManagementMvc.Models;

namespace GymManagementMvc.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tài khoản.")]
    public string Identifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    public UserRole Role { get; set; }
}
