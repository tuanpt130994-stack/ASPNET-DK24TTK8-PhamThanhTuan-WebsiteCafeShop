using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeShop.Models;

public class DonHang
{
    [Key] public int MaDonHang { get; set; }
    public int MaNguoiDung { get; set; }
    [MaxLength(100)] public string TenNguoiNhan { get; set; } = "";
    [Column(TypeName = "varchar(15)")] public string SoDienThoaiNhan { get; set; } = "";
    [MaxLength(250)] public string DiaChiGiao { get; set; } = "";
    [MaxLength(300)] public string? GhiChu { get; set; }
    [Column(TypeName = "decimal(18,0)")] public decimal TongTien { get; set; }
    public byte TrangThai { get; set; } = HangSo.TrangThaiDonHang.ChoXacNhan;
    public DateTime NgayDat { get; set; } = DateTime.Now;
    public DateTime? NgayCapNhat { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public List<ChiTietDonHang> ChiTiets { get; set; } = [];
}
