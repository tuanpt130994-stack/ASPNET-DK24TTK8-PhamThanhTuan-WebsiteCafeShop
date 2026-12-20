using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeShop.Models;

public class NguoiDung
{
    [Key] public int MaNguoiDung { get; set; }
    [MaxLength(100)] public string HoTen { get; set; } = "";
    [MaxLength(150)] public string Email { get; set; } = "";
    [Column(TypeName = "varchar(15)")] public string SoDienThoai { get; set; } = "";
    [MaxLength(100)] public string MatKhauHash { get; set; } = "";
    [MaxLength(250)] public string? DiaChi { get; set; }
    [MaxLength(20)] public string VaiTro { get; set; } = HangSo.VaiTro.KhachHang;
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public List<DonHang> DonHangs { get; set; } = [];
}
