using CafeShop.Models;
using CafeShop.ViewModels.CuaHang;

namespace CafeShop.Helpers;

public static class SanPhamQueryExtensions
{
    public static IQueryable<SanPham> DangBan(this IQueryable<SanPham> query) =>
        query.Where(s => s.TrangThai && s.DanhMuc.HienThi);

    public static IQueryable<SanPhamItemViewModel> ChieuThe(this IQueryable<SanPham> query) =>
        query.Select(s => new SanPhamItemViewModel(s.MaSanPham, s.TenSanPham, s.Gia,
            s.HinhAnh, s.DanhMuc.TenDanhMuc, s.TrangThai));
}
