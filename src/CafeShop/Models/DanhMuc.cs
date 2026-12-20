using System.ComponentModel.DataAnnotations;

namespace CafeShop.Models;

public class DanhMuc
{
    [Key] public int MaDanhMuc { get; set; }
    [MaxLength(100)] public string TenDanhMuc { get; set; } = "";
    [MaxLength(300)] public string? MoTa { get; set; }
    public bool HienThi { get; set; } = true;
    public List<SanPham> SanPhams { get; set; } = [];
}
