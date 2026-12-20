using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.ViewModels.Admin;
using CafeShop.ViewModels.Chung;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrangThai = CafeShop.Models.HangSo.TrangThaiDonHang;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.Admin)]
[Route("Admin/DonHang")]
public class AdminDonHangController(CafeDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(byte? trangThai, int trang = 1)
    {
        var query = db.DonHangs.AsNoTracking();
        if (trangThai.HasValue) query = query.Where(d => d.TrangThai == trangThai);

        var donHangs = await PhanTrangViewModel<AdminDonHangItemViewModel>.TaoAsync(
            query.OrderByDescending(d => d.NgayDat).ThenByDescending(d => d.MaDonHang)
                .Select(d => new AdminDonHangItemViewModel(d.MaDonHang, d.NguoiDung.HoTen, d.NgayDat, d.TongTien, d.TrangThai)),
            trang);
        return View(new AdminDonHangDanhSachViewModel(donHangs, trangThai));
    }

    [HttpGet("ChiTiet/{id:int}")]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var don = await db.DonHangs.AsNoTracking().Include(d => d.NguoiDung)
            .Include(d => d.ChiTiets).ThenInclude(c => c.SanPham).SingleOrDefaultAsync(d => d.MaDonHang == id);
        return don is null ? KhongTimThay() : View(new AdminDonHangChiTietViewModel(don));
    }

    [HttpPost("CapNhatTrangThai/{id:int}")]
    public async Task<IActionResult> CapNhatTrangThai(int id, [FromForm] byte? trangThaiMoi)
    {
        var query = db.DonHangs.Where(d => d.MaDonHang == id);
        var trangThaiCu = await query.Select(d => (byte?)d.TrangThai).SingleOrDefaultAsync();
        if (!trangThaiCu.HasValue) return KhongTimThay();

        var daDoi = 0;
        if (ModelState.IsValid && trangThaiMoi is { } moi && TrangThai.TiepTheo(trangThaiCu.Value).Contains(moi))
        {
            var ngay = DateTime.Now;
            daDoi = await query.Where(d => d.TrangThai == trangThaiCu.Value)
                .ExecuteUpdateAsync(u => u.SetProperty(d => d.TrangThai, moi).SetProperty(d => d.NgayCapNhat, ngay));
        }

        this.ThongBao(daDoi > 0 ? 36 : 37);
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private IActionResult KhongTimThay()
    {
        this.ThongBao(23);
        return RedirectToAction(nameof(Index));
    }
}
