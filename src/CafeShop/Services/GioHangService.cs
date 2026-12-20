using System.Text.Json;
using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.ViewModels.GioHang;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Services;

public record GioHangDong(int MaSanPham, int SoLuong);

public class GioHangService(IHttpContextAccessor accessor, CafeDbContext db)
{
    private const string Khoa = "GioHang";
    private const int ToiDa = 99;
    private ISession Session => accessor.HttpContext!.Session;

    private List<GioHangDong> Lay()
    {
        var json = Session.GetString(Khoa);
        return json is null ? [] : JsonSerializer.Deserialize<List<GioHangDong>>(json) ?? [];
    }

    private void Luu(List<GioHangDong> dong) => Session.SetString(Khoa, JsonSerializer.Serialize(dong));

    public int DemSoLuong() => Lay().Sum(d => d.SoLuong);

    public bool Them(int maSanPham, int soLuong)
    {
        var gio = Lay();
        var viTri = gio.FindIndex(d => d.MaSanPham == maSanPham);
        var tong = (viTri < 0 ? 0 : gio[viTri].SoLuong) + soLuong;
        if (tong > ToiDa) return false;

        var dong = new GioHangDong(maSanPham, tong);
        if (viTri < 0) gio.Add(dong);
        else gio[viTri] = dong;

        Luu(gio);
        return true;
    }

    public void CapNhat(IEnumerable<CapNhatGioHangDong> thayDoi)
    {
        var gio = Lay();
        var soLuong = thayDoi.GroupBy(d => d.MaSanPham).ToDictionary(g => g.Key, g => g.Last().SoLuong);
        for (var i = 0; i < gio.Count; i++)
        {
            if (soLuong.TryGetValue(gio[i].MaSanPham, out var moi))
                gio[i] = gio[i] with { SoLuong = moi };
        }

        if (gio.Count > 0) Luu(gio);
    }

    public void Xoa(int maSanPham)
    {
        var gio = Lay();
        if (gio.RemoveAll(d => d.MaSanPham == maSanPham) > 0) Luu(gio);
    }

    public void XoaTatCa() => Session.Remove(Khoa);

    public async Task<(GioHangViewModel Gio, bool DaLoaiSanPham)> TaiAsync()
    {
        var gio = Lay();
        if (gio.Count == 0) return (new GioHangViewModel([]), false);

        var ids = gio.Select(d => d.MaSanPham).ToArray();
        var sanPhams = await db.SanPhams.AsNoTracking().DangBan()
            .Where(s => ids.Contains(s.MaSanPham))
            .Select(s => new { s.MaSanPham, s.TenSanPham, s.HinhAnh, s.Gia })
            .ToDictionaryAsync(s => s.MaSanPham);

        var daLoai = gio.RemoveAll(d => !sanPhams.ContainsKey(d.MaSanPham)) > 0;
        if (daLoai) Luu(gio);

        var dong = gio.Select(d =>
        {
            var sp = sanPhams[d.MaSanPham];
            return new GioHangDongViewModel(d.MaSanPham, sp.TenSanPham, sp.HinhAnh, sp.Gia, d.SoLuong);
        }).ToList();
        return (new GioHangViewModel(dong), daLoai);
    }
}
