using CafeShop.Models;
using CafeShop.ViewModels.Chung;
using CafeShop.ViewModels.CuaHang;

namespace CafeShop.ViewModels.Admin;

public record SanPhamQuanTriViewModel(PhanTrangViewModel<SanPhamItemViewModel> SanPhams,
    List<DanhMuc> DanhMucs, string? TuKhoa, int? MaDanhMuc);
