using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.TaiKhoan;

public class DangNhapViewModel
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự.")]
    public string Email
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string MatKhau { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
