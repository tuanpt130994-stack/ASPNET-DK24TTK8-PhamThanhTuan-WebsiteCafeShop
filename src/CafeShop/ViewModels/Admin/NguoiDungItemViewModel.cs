using CafeShop.ViewModels.Chung;

namespace CafeShop.ViewModels.Admin;

public record NguoiDungItemViewModel(int MaNguoiDung, string HoTen, string Email, string SoDienThoai,
    string VaiTro, bool TrangThai, DateTime NgayTao, int SoDonHang);

public record NguoiDungDanhSachViewModel(PhanTrangViewModel<NguoiDungItemViewModel> NguoiDungs, string? TuKhoa);
