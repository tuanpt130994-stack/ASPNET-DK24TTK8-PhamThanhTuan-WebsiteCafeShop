using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CafeShop.ViewModels.Admin;

public class DanhMucFormViewModel
{
    [BindNever] public int MaDanhMuc { get; set; }

    [Display(Name = "Tên danh mục")]
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
    public string TenDanhMuc
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    [Display(Name = "Mô tả")]
    [StringLength(300, ErrorMessage = "Mô tả tối đa 300 ký tự.")]
    public string? MoTa { get; set; }

    [Display(Name = "Hiển thị cho khách")]
    public bool HienThi { get; set; } = true;
}
