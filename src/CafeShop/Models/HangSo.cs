namespace CafeShop.Models;

public static class HangSo
{
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string KhachHang = "KhachHang";
    }

    public static class TrangThaiDonHang
    {
        public const byte ChoXacNhan = 0, DangGiao = 1, HoanThanh = 2, DaHuy = 3;
        public static IReadOnlyList<byte> TatCa { get; } = [ChoXacNhan, DangGiao, HoanThanh, DaHuy];

        public static string Ten(byte trangThai) => trangThai switch
        {
            ChoXacNhan => "Chờ xác nhận",
            DangGiao => "Đang giao",
            HoanThanh => "Hoàn thành",
            DaHuy => "Đã hủy",
            _ => "Không rõ"
        };

        public static string MauBadge(byte trangThai) => trangThai switch
        {
            ChoXacNhan => "warning",
            DangGiao => "info",
            HoanThanh => "success",
            DaHuy => "secondary",
            _ => "light"
        };

        public static byte[] TiepTheo(byte trangThai) => trangThai switch
        {
            ChoXacNhan => [DangGiao, DaHuy],
            DangGiao => [HoanThanh, DaHuy],
            _ => []
        };
    }
}
