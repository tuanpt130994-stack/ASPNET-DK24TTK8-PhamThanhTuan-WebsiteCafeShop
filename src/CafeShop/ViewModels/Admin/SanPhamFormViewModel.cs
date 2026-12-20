using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CafeShop.ViewModels.Admin;

public class SanPhamFormViewModel
{
    [BindNever] public int MaSanPham { get; set; }

    [Display(Name = "Danh mục")]
    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int? MaDanhMuc { get; set; }

    [Display(Name = "Tên sản phẩm")]
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(150, ErrorMessage = "Tên sản phẩm tối đa 150 ký tự.")]
    public string TenSanPham
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    [Display(Name = "Mô tả")]
    [StringLength(1000, ErrorMessage = "Mô tả tối đa 1.000 ký tự.")]
    public string? MoTa { get; set; }

    [Display(Name = "Giá (VNĐ)")]
    [Required(ErrorMessage = "Vui lòng nhập giá.")]
    [Range(1000, 100000000, ErrorMessage = "Giá phải từ 1.000 đến 100.000.000.")]
    public decimal? Gia { get; set; }

    [Display(Name = "Đang bán")]
    public bool TrangThai { get; set; } = true;

    [Display(Name = "Ảnh sản phẩm")] public IFormFile? HinhMoi { get; set; }
    [BindNever] public string? HinhHienTai { get; set; }
    [BindNever] public IEnumerable<SelectListItem> DanhMucs { get; set; } = [];
}
