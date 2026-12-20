using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Services;
using CafeShop.ViewModels.GioHang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

[Route("gio-hang")]
public class GioHangController(CafeDbContext db, GioHangService gio) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var (vm, daLoai) = await gio.TaiAsync();
        if (daLoai) this.ThongBao(19);
        return View(vm);
    }

    [HttpPost("them")]
    public async Task<IActionResult> Them([FromForm] int maSanPham, [FromForm] int soLuong = 1)
    {
        var ten = await db.SanPhams.AsNoTracking().DangBan().Where(s => s.MaSanPham == maSanPham)
            .Select(s => s.TenSanPham).SingleOrDefaultAsync();
        if (ten is null) return Json(ThongBaoExtensions.ChoAjax(14, gio.DemSoLuong()));
        if (!ModelState.IsValid || soLuong > 99 || !gio.Them(maSanPham, Math.Max(1, soLuong)))
            return Json(ThongBaoExtensions.ChoAjax(15, gio.DemSoLuong()));

        return Json(ThongBaoExtensions.ChoAjax(13, gio.DemSoLuong(), ten));
    }

    [HttpPost("cap-nhat")]
    public async Task<IActionResult> CapNhat(List<CapNhatGioHangDong> dong)
    {
        if (!ModelState.IsValid)
        {
            var (vm, daLoai) = await gio.TaiAsync();
            if (daLoai) this.ThongBao(19);
            return View(nameof(Index), vm);
        }

        gio.CapNhat(dong);
        this.ThongBao(16);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("xoa/{maSanPham:int}")]
    public IActionResult Xoa(int maSanPham)
    {
        gio.Xoa(maSanPham);
        this.ThongBao(17);
        return RedirectToAction(nameof(Index));
    }
}
