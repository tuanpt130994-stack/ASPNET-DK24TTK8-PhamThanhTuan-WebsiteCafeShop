namespace CafeShop.ViewModels.GioHang;

public record GioHangDongViewModel(int MaSanPham, string TenSanPham, string? HinhAnh, decimal DonGia, int SoLuong)
{
    public decimal ThanhTien => DonGia * SoLuong;
}
