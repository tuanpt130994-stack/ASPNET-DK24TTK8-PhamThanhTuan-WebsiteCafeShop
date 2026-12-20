using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.TaiKhoan;

public class DoiMatKhauViewModel
{
    [Display(Name = "Mật khẩu hiện tại")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    [DataType(DataType.Password)]
    public string MatKhauHienTai { get; set; } = "";

    [Display(Name = "Mật khẩu mới")]
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = NoiDungValidate.DoDaiMatKhau)]
    [DataType(DataType.Password)]
    public string MatKhauMoi { get; set; } = "";

    [Display(Name = "Nhập lại mật khẩu")]
    [Required(ErrorMessage = NoiDungValidate.NhapLaiMatKhau)]
    [Compare(nameof(MatKhauMoi), ErrorMessage = NoiDungValidate.MatKhauKhongKhop)]
    [DataType(DataType.Password)]
    public string NhapLaiMatKhauMoi { get; set; } = "";
}
