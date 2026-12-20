using CafeShop.Models;
using CafeShop.ViewModels.DonHang;

namespace CafeShop.ViewModels.Admin;

public class AdminDonHangChiTietViewModel(Models.DonHang don) : DonHangChiTietViewModel(don)
{
    public string HoTenKhach { get; } = don.NguoiDung.HoTen;
    public string EmailKhach { get; } = don.NguoiDung.Email;
    public string SoDienThoaiKhach { get; } = don.NguoiDung.SoDienThoai;
    public byte[] TrangThaiTiepTheo { get; } = HangSo.TrangThaiDonHang.TiepTheo(don.TrangThai);
}
