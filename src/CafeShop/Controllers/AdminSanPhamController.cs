using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.Services;
using CafeShop.ViewModels.Admin;
using CafeShop.ViewModels.Chung;
using CafeShop.ViewModels.CuaHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.Admin)]
[Route("Admin/SanPham")]
public class AdminSanPhamController(CafeDbContext db, LuuTruAnhService anh) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? tuKhoa, int? maDanhMuc, int trang = 1)
    {
        tuKhoa = tuKhoa?.Trim();
        var query = db.SanPhams.AsNoTracking();
        if (!string.IsNullOrEmpty(tuKhoa)) query = query.Where(s => s.TenSanPham.Contains(tuKhoa));
        if (maDanhMuc.HasValue) query = query.Where(s => s.MaDanhMuc == maDanhMuc);

        var sanPhams = await PhanTrangViewModel<SanPhamItemViewModel>.TaoAsync(
            query.OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSanPham).ChieuThe(), trang);
        return View(new SanPhamQuanTriViewModel(sanPhams, await DanhMucsAsync(), tuKhoa, maDanhMuc));
    }

    [HttpGet("Them")]
    public Task<IActionResult> Them() => HienFormAsync(nameof(Them), new SanPhamFormViewModel());

    [HttpPost("Them")]
    public Task<IActionResult> Them(SanPhamFormViewModel vm) => LuuAsync(vm, new SanPham(), nameof(Them));

    [HttpGet("Sua/{id:int}")]
    public async Task<IActionResult> Sua(int id)
    {
        var vm = await db.SanPhams.AsNoTracking().Where(s => s.MaSanPham == id).Select(s => new SanPhamFormViewModel
        {
            MaSanPham = s.MaSanPham, MaDanhMuc = s.MaDanhMuc, TenSanPham = s.TenSanPham, MoTa = s.MoTa,
            Gia = s.Gia, TrangThai = s.TrangThai, HinhHienTai = s.HinhAnh
        }).SingleOrDefaultAsync();
        return vm is null ? VeDanhSach(20) : await HienFormAsync(nameof(Sua), vm);
    }

    [HttpPost("Sua/{id:int}")]
    public async Task<IActionResult> Sua(int id, SanPhamFormViewModel vm)
    {
        var sanPham = await db.SanPhams.FindAsync(id);
        return sanPham is null ? VeDanhSach(20) : await LuuAsync(vm, sanPham, nameof(Sua));
    }

    [HttpPost("Xoa/{id:int}")]
    public async Task<IActionResult> Xoa(int id)
    {
        var sanPham = await db.SanPhams.FindAsync(id);
        if (sanPham is null) return VeDanhSach(20);
        if (await db.ChiTietDonHangs.AnyAsync(c => c.MaSanPham == id)) return VeDanhSach(34);

        db.SanPhams.Remove(sanPham);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await XuLyXungDotAsync(id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return VeDanhSach(34);
        }

        anh.Xoa(sanPham.HinhAnh);
        return VeDanhSach(33);
    }

    [HttpPost("DoiTrangThai/{id:int}")]
    public async Task<IActionResult> DoiTrangThai(int id)
    {
        var sanPham = await db.SanPhams.FindAsync(id);
        if (sanPham is null) return VeDanhSach(20);
        sanPham.TrangThai = !sanPham.TrangThai;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await XuLyXungDotAsync(id);
        }

        this.ThongBao(35, sanPham.TrangThai ? "Đang bán" : "Ngừng bán");
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> LuuAsync(SanPhamFormViewModel vm, SanPham sanPham, string view)
    {
        vm.MaSanPham = sanPham.MaSanPham;
        vm.HinhHienTai = sanPham.HinhAnh;
        if (vm.MaDanhMuc is > 0 && !await db.DanhMucs.AnyAsync(d => d.MaDanhMuc == vm.MaDanhMuc))
            ModelState.AddModelError(nameof(vm.MaDanhMuc), "Danh mục không tồn tại.");
        if (vm.Gia is { } gia && gia != decimal.Truncate(gia))
            ModelState.AddModelError(nameof(vm.Gia), "Giá phải là số nguyên.");
        if (vm.HinhMoi is not null && await LuuTruAnhService.KiemTraAsync(vm.HinhMoi) is { } loi)
            ModelState.AddModelError(nameof(vm.HinhMoi), loi);
        if (!ModelState.IsValid) return await HienFormAsync(view, vm);

        string? hinhMoi = null;
        if (vm.HinhMoi is not null)
        {
            try
            {
                hinhMoi = await anh.LuuAsync(vm.HinhMoi);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ModelState.AddModelError(nameof(vm.HinhMoi), "Không thể lưu ảnh sản phẩm. Vui lòng thử lại.");
                return await HienFormAsync(view, vm);
            }
        }

        sanPham.MaDanhMuc = vm.MaDanhMuc!.Value;
        sanPham.TenSanPham = vm.TenSanPham;
        sanPham.MoTa = vm.MoTa?.Trim();
        sanPham.Gia = vm.Gia!.Value;
        sanPham.TrangThai = vm.TrangThai;
        sanPham.HinhAnh = hinhMoi ?? sanPham.HinhAnh;

        var themMoi = vm.MaSanPham == 0;
        if (themMoi) db.SanPhams.Add(sanPham);
        var daLuu = false;
        try
        {
            await db.SaveChangesAsync();
            daLuu = true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return await XuLyXungDotAsync(vm.MaSanPham);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            ModelState.AddModelError(nameof(vm.MaDanhMuc), "Danh mục không tồn tại.");
            return await HienFormAsync(view, vm);
        }
        finally
        {
            if (!daLuu) anh.Xoa(hinhMoi);
        }

        if (hinhMoi is not null) anh.Xoa(vm.HinhHienTai);
        return VeDanhSach(themMoi ? 31 : 32);
    }

    private Task<List<DanhMuc>> DanhMucsAsync() =>
        db.DanhMucs.AsNoTracking().OrderBy(d => d.TenDanhMuc).ToListAsync();

    private async Task<IActionResult> HienFormAsync(string view, SanPhamFormViewModel vm)
    {
        vm.DanhMucs = new SelectList(await DanhMucsAsync(), nameof(DanhMuc.MaDanhMuc), nameof(DanhMuc.TenDanhMuc));
        return View(view, vm);
    }

    private IActionResult VeDanhSach(int tb)
    {
        this.ThongBao(tb);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> XuLyXungDotAsync(int id)
    {
        if (!await db.SanPhams.AnyAsync(s => s.MaSanPham == id)) return VeDanhSach(20);
        return StatusCode(StatusCodes.Status409Conflict);
    }
}
