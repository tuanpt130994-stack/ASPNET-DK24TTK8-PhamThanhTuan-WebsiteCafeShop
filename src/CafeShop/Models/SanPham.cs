using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeShop.Models;

public class SanPham
{
    [Key] public int MaSanPham { get; set; }
    public int MaDanhMuc { get; set; }
    [MaxLength(150)] public string TenSanPham { get; set; } = "";
    [MaxLength(1000)] public string? MoTa { get; set; }
    [Column(TypeName = "decimal(18,0)")] public decimal Gia { get; set; }
    [MaxLength(255), ConcurrencyCheck] public string? HinhAnh { get; set; }
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public DanhMuc DanhMuc { get; set; } = null!;
}
