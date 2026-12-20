using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.TaiKhoan;

public class HoSoViewModel
{
    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự.")]
    public string HoTen
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    [Display(Name = "Email")] public string? Email { get; set; }

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(NoiDungValidate.MauDienThoai, ErrorMessage = NoiDungValidate.DienThoai)]
    public string SoDienThoai { get; set; } = "";

    [Display(Name = "Địa chỉ")]
    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    public string? DiaChi { get; set; }
}
