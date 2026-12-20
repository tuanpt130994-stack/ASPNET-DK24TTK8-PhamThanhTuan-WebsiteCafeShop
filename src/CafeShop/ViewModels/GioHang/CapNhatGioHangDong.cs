using System.ComponentModel.DataAnnotations;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.GioHang;

public class CapNhatGioHangDong
{
    public int MaSanPham { get; set; }

    [Display(Name = "Số lượng")]
    [Range(1, 99, ErrorMessage = NoiDungValidate.SoLuong)]
    public int SoLuong { get; set; }
}
