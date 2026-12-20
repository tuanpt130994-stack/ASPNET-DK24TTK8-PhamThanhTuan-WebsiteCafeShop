using System.Globalization;

namespace CafeShop.Helpers;

public static class DinhDangExtensions
{
    private static readonly CultureInfo TiengViet = new("vi-VN");
    public static string DinhDangTien(this decimal gia) => gia.ToString("N0", TiengViet) + " ₫";
    public static string MaDonHienThi(this int maDonHang) => $"DH{maDonHang:D6}";
    public static string NgayGio(this DateTime ngay) => ngay.ToString("dd/MM/yyyy HH:mm", TiengViet);
    public static string DuongDanAnh(this string? ten) =>
        string.IsNullOrEmpty(ten) ? "~/images/khong-co-anh.png" : $"~/uploads/sanpham/{Uri.EscapeDataString(ten)}";
}
