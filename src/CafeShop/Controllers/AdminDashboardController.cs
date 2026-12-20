using CafeShop.Data;
using CafeShop.Models;
using CafeShop.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrangThai = CafeShop.Models.HangSo.TrangThaiDonHang;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.Admin)]
[Route("Admin")]
public class AdminDashboardController(CafeDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var donHangs = db.DonHangs.AsNoTracking();
        var thongKe = await donHangs.GroupBy(d => d.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoDon = g.Count(), DoanhThu = g.Sum(d => d.TongTien) }).ToListAsync();
        var soDon = thongKe.ToDictionary(x => x.TrangThai, x => x.SoDon);
        var doanhThu = thongKe.SingleOrDefault(x => x.TrangThai == TrangThai.HoanThanh)?.DoanhThu ?? 0M;

        var top = await db.ChiTietDonHangs.AsNoTracking().Where(c => c.DonHang.TrangThai == TrangThai.HoanThanh)
            .GroupBy(c => new { c.MaSanPham, c.SanPham.TenSanPham })
            .Select(g => new { g.Key.TenSanPham, SoLuongBan = g.Sum(c => (long)c.SoLuong) })
            .OrderByDescending(s => s.SoLuongBan).ThenBy(s => s.TenSanPham).Take(5)
            .Select(s => new SanPhamBanChayViewModel(s.TenSanPham, s.SoLuongBan)).ToListAsync();

        var donMoi = await donHangs.OrderByDescending(d => d.NgayDat).ThenByDescending(d => d.MaDonHang).Take(5)
            .Select(d => new AdminDonHangItemViewModel(d.MaDonHang, d.NguoiDung.HoTen, d.NgayDat, d.TongTien, d.TrangThai))
            .ToListAsync();
        var tongSanPham = await db.SanPhams.CountAsync();
        var tongKhach = await db.NguoiDungs.CountAsync(n => n.VaiTro == HangSo.VaiTro.KhachHang);

        return View(new DashboardViewModel(tongSanPham, tongKhach, soDon.Values.Sum(),
            soDon.GetValueOrDefault(TrangThai.ChoXacNhan), doanhThu, soDon, top, donMoi));
    }
}
