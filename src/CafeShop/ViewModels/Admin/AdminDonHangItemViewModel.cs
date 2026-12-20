using CafeShop.Helpers;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.Admin;

public record AdminDonHangItemViewModel(int MaDonHang, string TenKhach, DateTime NgayDat, decimal TongTien, byte TrangThai)
{
    public string MaHienThi => MaDonHang.MaDonHienThi();
}

public record AdminDonHangDanhSachViewModel(PhanTrangViewModel<AdminDonHangItemViewModel> DonHangs, byte? TrangThaiDangLoc);
