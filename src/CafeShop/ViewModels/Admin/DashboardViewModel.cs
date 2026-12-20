namespace CafeShop.ViewModels.Admin;

public record SanPhamBanChayViewModel(string TenSanPham, long SoLuongBan);

public record DashboardViewModel(int TongSanPham, int TongKhachHang, int TongDonHang, int DonChoXacNhan,
    decimal DoanhThu, Dictionary<byte, int> SoDonTheoTrangThai, List<SanPhamBanChayViewModel> TopSanPham,
    List<AdminDonHangItemViewModel> DonMoiNhat);
