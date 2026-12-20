using CafeShop.Helpers;

namespace CafeShop.ViewModels.DonHang;

public record DonHangTomTatViewModel(int MaDonHang, DateTime NgayDat, decimal TongTien, byte TrangThai, int SoSanPham)
{
    public string MaHienThi => MaDonHang.MaDonHienThi();
}
