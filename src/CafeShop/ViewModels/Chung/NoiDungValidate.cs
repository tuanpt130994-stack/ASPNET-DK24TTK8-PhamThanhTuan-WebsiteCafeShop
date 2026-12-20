namespace CafeShop.ViewModels.Chung;

public static class NoiDungValidate
{
    public const string MauDienThoai = "^0[0-9]{9}$";
    public const string DienThoai = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.";
    public const string DoDaiMatKhau = "Mật khẩu từ 6 đến 50 ký tự.";
    public const string NhapLaiMatKhau = "Vui lòng nhập lại mật khẩu.";
    public const string MatKhauKhongKhop = "Mật khẩu nhập lại không khớp.";
    public const string SoLuong = "Số lượng phải từ 1 đến 99.";
}
