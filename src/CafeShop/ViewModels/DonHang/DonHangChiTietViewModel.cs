using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.ViewModels.GioHang;

namespace CafeShop.ViewModels.DonHang;

public class DonHangChiTietViewModel(Models.DonHang don)
{
    public int MaDonHang { get; } = don.MaDonHang;
    public string MaHienThi { get; } = don.MaDonHang.MaDonHienThi();
    public DateTime NgayDat { get; } = don.NgayDat;
    public DateTime? NgayCapNhat { get; } = don.NgayCapNhat;
    public byte TrangThai { get; } = don.TrangThai;
    public string TenNguoiNhan { get; } = don.TenNguoiNhan;
    public string SoDienThoaiNhan { get; } = don.SoDienThoaiNhan;
    public string DiaChiGiao { get; } = don.DiaChiGiao;
    public string? GhiChu { get; } = don.GhiChu;
    public decimal TongTien { get; } = don.TongTien;
    public IReadOnlyList<GioHangDongViewModel> Dong { get; } = don.ChiTiets.OrderBy(c => c.MaChiTiet)
        .Select(c => new GioHangDongViewModel(c.MaSanPham, c.SanPham.TenSanPham, c.SanPham.HinhAnh, c.DonGia, c.SoLuong))
        .ToList();
    public bool CoTheHuy => TrangThai == HangSo.TrangThaiDonHang.ChoXacNhan;
}
