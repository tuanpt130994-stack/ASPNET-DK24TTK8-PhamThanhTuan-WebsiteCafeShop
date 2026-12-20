using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.ViewModels.CuaHang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

public class TrangChuController(CafeDbContext db) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var danhMucs = await db.DanhMucs.AsNoTracking().Where(d => d.HienThi)
            .OrderBy(d => d.MaDanhMuc).ToListAsync();
        var sanPhamMoi = await db.SanPhams.AsNoTracking().DangBan()
            .OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSanPham)
            .Take(8).ChieuThe().ToListAsync();
        return View(new TrangChuViewModel(danhMucs, sanPhamMoi));
    }
}
