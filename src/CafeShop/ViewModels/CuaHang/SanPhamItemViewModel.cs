namespace CafeShop.ViewModels.CuaHang;

public record SanPhamItemViewModel(int MaSanPham, string TenSanPham, decimal Gia,
    string? HinhAnh, string TenDanhMuc, bool TrangThai);
