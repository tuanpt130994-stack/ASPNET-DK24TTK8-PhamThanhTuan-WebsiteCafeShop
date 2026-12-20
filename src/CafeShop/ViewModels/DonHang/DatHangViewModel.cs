using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;
using CafeShop.ViewModels.GioHang;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CafeShop.ViewModels.DonHang;

public class DatHangViewModel
{
    [Display(Name = "Tên người nhận")]
    [Required(ErrorMessage = "Vui lòng nhập tên người nhận.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 100 ký tự.")]
    public string TenNguoiNhan
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    [Display(Name = "Số điện thoại nhận hàng")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(NoiDungValidate.MauDienThoai, ErrorMessage = NoiDungValidate.DienThoai)]
    public string SoDienThoaiNhan { get; set; } = "";

    [Display(Name = "Địa chỉ giao hàng")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
    public string DiaChiGiao { get; set; } = "";

    [Display(Name = "Ghi chú")]
    [StringLength(300, ErrorMessage = "Ghi chú tối đa 300 ký tự.")]
    public string? GhiChu { get; set; }

    [BindNever] public GioHangViewModel Gio { get; set; } = new([]);
}
