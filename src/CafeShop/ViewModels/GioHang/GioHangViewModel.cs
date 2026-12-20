namespace CafeShop.ViewModels.GioHang;

public record GioHangViewModel(IReadOnlyList<GioHangDongViewModel> Dong)
{
    public decimal TongTien => Dong.Sum(d => d.ThanhTien);
}
