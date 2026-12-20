using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.ViewModels.Admin;
using CafeShop.ViewModels.Chung;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.Admin)]
[Route("Admin/NguoiDung")]
public class AdminNguoiDungController(CafeDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        tuKhoa = tuKhoa?.Trim();
        var query = db.NguoiDungs.AsNoTracking();
        if (!string.IsNullOrEmpty(tuKhoa))
            query = query.Where(n => n.HoTen.Contains(tuKhoa) || n.Email.Contains(tuKhoa));

        var nguoiDungs = await PhanTrangViewModel<NguoiDungItemViewModel>.TaoAsync(
            query.OrderByDescending(n => n.NgayTao).ThenByDescending(n => n.MaNguoiDung)
                .Select(n => new NguoiDungItemViewModel(n.MaNguoiDung, n.HoTen, n.Email, n.SoDienThoai,
                    n.VaiTro, n.TrangThai, n.NgayTao, n.DonHangs.Count)), trang);
        return View(new NguoiDungDanhSachViewModel(nguoiDungs, tuKhoa));
    }

    [HttpPost("DoiTrangThai/{id:int}")]
    public async Task<IActionResult> DoiTrangThai(int id, string? tuKhoa, int trang = 1)
    {
        var nd = await db.NguoiDungs.FindAsync(id);

        if (nd is null) this.ThongBao(41);
        else if (nd.VaiTro == HangSo.VaiTro.Admin) this.ThongBao(40);
        else
        {
            nd.TrangThai = !nd.TrangThai;
            await db.SaveChangesAsync();
            this.ThongBao(nd.TrangThai ? 39 : 38, nd.Email);
        }

        return RedirectToAction(nameof(Index), new { tuKhoa, trang });
    }
}
