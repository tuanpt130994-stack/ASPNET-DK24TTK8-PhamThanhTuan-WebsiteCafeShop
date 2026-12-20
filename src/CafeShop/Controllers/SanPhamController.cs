using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.ViewModels.Chung;
using CafeShop.ViewModels.CuaHang;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

[Route("san-pham")]
public class SanPhamController(CafeDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int? maDanhMuc, string? tuKhoa, int trang = 1)
    {
        tuKhoa = tuKhoa?.Trim();
        var query = db.SanPhams.AsNoTracking().DangBan();
        if (maDanhMuc.HasValue) query = query.Where(s => s.MaDanhMuc == maDanhMuc);
        if (!string.IsNullOrEmpty(tuKhoa)) query = query.Where(s => s.TenSanPham.Contains(tuKhoa));

        var sanPhams = await PhanTrangViewModel<SanPhamItemViewModel>.TaoAsync(
            query.OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSanPham).ChieuThe(), trang, 9);
        var danhMucs = await db.DanhMucs.AsNoTracking().Where(d => d.HienThi)
            .OrderBy(d => d.MaDanhMuc).ToListAsync();
        return View(new SanPhamDanhSachViewModel(danhMucs, sanPhams, maDanhMuc, tuKhoa));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var sanPhams = db.SanPhams.AsNoTracking().DangBan();
        var vm = await sanPhams.Where(s => s.MaSanPham == id)
            .Select(s => new SanPhamChiTietViewModel(s.MaSanPham, s.MaDanhMuc, s.TenSanPham,
                s.MoTa, s.Gia, s.HinhAnh, s.DanhMuc.TenDanhMuc)).SingleOrDefaultAsync();

        if (vm is null)
        {
            this.ThongBao(20);
            return RedirectToAction(nameof(Index));
        }

        vm.LienQuan = await sanPhams.Where(s => s.MaDanhMuc == vm.MaDanhMuc && s.MaSanPham != id)
            .OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSanPham)
            .Take(4).ChieuThe().ToListAsync();
        return View(vm);
    }
}
