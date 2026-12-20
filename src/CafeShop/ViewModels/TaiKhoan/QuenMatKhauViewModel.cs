using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.TaiKhoan;

public class QuenMatKhauViewModel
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

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(NoiDungValidate.MauDienThoai, ErrorMessage = NoiDungValidate.DienThoai)]
    public string SoDienThoai { get; set; } = "";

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
