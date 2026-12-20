namespace CafeShop.ViewModels.CuaHang;

public record SanPhamChiTietViewModel(int MaSanPham, int MaDanhMuc, string TenSanPham,
    string? MoTa, decimal Gia, string? HinhAnh, string TenDanhMuc)
{
    public List<SanPhamItemViewModel> LienQuan { get; set; } = [];
}
