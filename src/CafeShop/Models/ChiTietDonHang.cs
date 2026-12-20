using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeShop.Models;

public class ChiTietDonHang
{
    [Key] public int MaChiTiet { get; set; }
    public int MaDonHang { get; set; }
    public int MaSanPham { get; set; }
    public int SoLuong { get; set; }
    [Column(TypeName = "decimal(18,0)")] public decimal DonGia { get; set; }
    public DonHang DonHang { get; set; } = null!;
    public SanPham SanPham { get; set; } = null!;
}
