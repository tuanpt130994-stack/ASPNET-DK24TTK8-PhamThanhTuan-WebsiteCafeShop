using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.ViewModels.Admin;
using CafeShop.ViewModels.Chung;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.Admin)]
[Route("Admin/DanhMuc")]
public class AdminDanhMucController(CafeDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int trang = 1)
    {
        var query = db.DanhMucs.AsNoTracking().OrderBy(d => d.TenDanhMuc).ThenBy(d => d.MaDanhMuc)
            .Select(d => new DanhMucItemViewModel(d.MaDanhMuc, d.TenDanhMuc, d.MoTa, d.HienThi, d.SanPhams.Count));
        return View(await PhanTrangViewModel<DanhMucItemViewModel>.TaoAsync(query, trang));
    }

    [HttpGet("Them")]
    public IActionResult Them() => View(new DanhMucFormViewModel());

    [HttpPost("Them")]
    public Task<IActionResult> Them(DanhMucFormViewModel vm) => LuuAsync(vm, new DanhMuc(), nameof(Them));

    [HttpGet("Sua/{id:int}")]
    public async Task<IActionResult> Sua(int id)
    {
        var vm = await db.DanhMucs.AsNoTracking().Where(d => d.MaDanhMuc == id)
            .Select(d => new DanhMucFormViewModel
            {
                MaDanhMuc = d.MaDanhMuc, TenDanhMuc = d.TenDanhMuc, MoTa = d.MoTa, HienThi = d.HienThi
            }).SingleOrDefaultAsync();
        return vm is null ? VeDanhSach(30) : View(vm);
    }

    [HttpPost("Sua/{id:int}")]
    public async Task<IActionResult> Sua(int id, DanhMucFormViewModel vm)
    {
        var danhMuc = await db.DanhMucs.FindAsync(id);
        return danhMuc is null ? VeDanhSach(30) : await LuuAsync(vm, danhMuc, nameof(Sua));
    }

    [HttpPost("Xoa/{id:int}")]
    public async Task<IActionResult> Xoa(int id)
    {
        var danhMuc = await db.DanhMucs.FindAsync(id);
        if (danhMuc is null) return VeDanhSach(30);
        if (await db.SanPhams.AnyAsync(s => s.MaDanhMuc == id)) return VeDanhSach(29);

        db.DanhMucs.Remove(danhMuc);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return VeDanhSach(30);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return VeDanhSach(29);
        }
        return VeDanhSach(28);
    }

    private async Task<IActionResult> LuuAsync(DanhMucFormViewModel vm, DanhMuc danhMuc, string view)
    {
        vm.MaDanhMuc = danhMuc.MaDanhMuc;
        if (!ModelState.IsValid) return View(view, vm);
        if (await db.DanhMucs.AnyAsync(d => d.MaDanhMuc != vm.MaDanhMuc && d.TenDanhMuc == vm.TenDanhMuc))
            return TrungTen(view, vm);

        danhMuc.TenDanhMuc = vm.TenDanhMuc;
        danhMuc.MoTa = vm.MoTa?.Trim();
        danhMuc.HienThi = vm.HienThi;
        var themMoi = vm.MaDanhMuc == 0;
        if (themMoi) db.DanhMucs.Add(danhMuc);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return VeDanhSach(30);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return TrungTen(view, vm);
        }

        return VeDanhSach(themMoi ? 26 : 27);
    }

    private IActionResult TrungTen(string view, DanhMucFormViewModel vm)
    {
        ModelState.AddModelError(nameof(vm.TenDanhMuc), "Tên danh mục đã tồn tại.");
        return View(view, vm);
    }

    private IActionResult VeDanhSach(int tb)
    {
        this.ThongBao(tb);
        return RedirectToAction(nameof(Index));
    }
}
