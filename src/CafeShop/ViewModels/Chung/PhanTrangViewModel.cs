using Microsoft.EntityFrameworkCore;

namespace CafeShop.ViewModels.Chung;

public record ThongTinPhanTrang(int Trang, int TongTrang, int TongSo);

public record PhanTrangViewModel<T>(List<T> Items, int Trang, int TongTrang, int TongSo)
    : ThongTinPhanTrang(Trang, TongTrang, TongSo)
{
    public static async Task<PhanTrangViewModel<T>> TaoAsync(IQueryable<T> query, int trang, int soDong = 10)
    {
        var tongSo = await query.CountAsync();
        var tongTrang = (int)Math.Ceiling((double)tongSo / soDong);
        trang = Math.Clamp(trang, 1, Math.Max(1, tongTrang));
        var items = await query.Skip((trang - 1) * soDong).Take(soDong).ToListAsync();
        return new(items, trang, tongTrang, tongSo);
    }
}
