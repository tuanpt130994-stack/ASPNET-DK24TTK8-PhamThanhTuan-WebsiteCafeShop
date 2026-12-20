using CafeShop.Models;
using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.CuaHang;

public record SanPhamDanhSachViewModel(List<DanhMuc> DanhMucs, PhanTrangViewModel<SanPhamItemViewModel> SanPhams,
    int? MaDanhMuc, string? TuKhoa);
