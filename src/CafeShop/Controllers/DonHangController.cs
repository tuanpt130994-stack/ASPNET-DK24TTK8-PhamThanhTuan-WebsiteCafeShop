using System.Data;
using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.Services;
using CafeShop.ViewModels.Chung;
using CafeShop.ViewModels.DonHang;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrangThai = CafeShop.Models.HangSo.TrangThaiDonHang;

namespace CafeShop.Controllers;

[Authorize(Roles = HangSo.VaiTro.KhachHang)]
public class DonHangController(CafeDbContext db, GioHangService gio) : Controller
{
    [HttpGet("dat-hang")]
    public async Task<IActionResult> DatHang()
    {
        var (vmGio, daLoai) = await gio.TaiAsync();
        if (daLoai || vmGio.Dong.Count == 0) return VeGioHang(daLoai);

        var id = User.MaNguoiDung();
        var vm = await db.NguoiDungs.AsNoTracking().Where(n => n.MaNguoiDung == id).Select(n => new DatHangViewModel
        {
            TenNguoiNhan = n.HoTen, SoDienThoaiNhan = n.SoDienThoai, DiaChiGiao = n.DiaChi ?? ""
        }).SingleOrDefaultAsync();
        if (vm is null) return Challenge();

        vm.Gio = vmGio;
        return View(vm);
    }

    [HttpPost("dat-hang")]
    public async Task<IActionResult> DatHang(DatHangViewModel vm)
    {
        // Giữ giá và khả năng bán ổn định từ lúc kiểm tra tới lúc lưu đơn.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead);
        var (vmGio, daLoai) = await gio.TaiAsync();
        if (daLoai || vmGio.Dong.Count == 0) return VeGioHang(daLoai);

        vm.Gio = vmGio;
        if (!ModelState.IsValid) return View(vm);

        var don = new DonHang
        {
            MaNguoiDung = User.MaNguoiDung(),
            TenNguoiNhan = vm.TenNguoiNhan,
            SoDienThoaiNhan = vm.SoDienThoaiNhan,
            DiaChiGiao = vm.DiaChiGiao.Trim(),
            GhiChu = vm.GhiChu?.Trim(),
            TongTien = vmGio.TongTien,
            ChiTiets = vmGio.Dong.Select(d => new ChiTietDonHang
            {
                MaSanPham = d.MaSanPham, SoLuong = d.SoLuong, DonGia = d.DonGia
            }).ToList()
        };
        db.DonHangs.Add(don);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        gio.XoaTatCa();
        this.ThongBao(22, don.MaDonHang.MaDonHienThi());
        return RedirectToAction(nameof(ChiTiet), new { id = don.MaDonHang });
    }

    [HttpGet("don-hang")]
    public async Task<IActionResult> Index(int trang = 1)
    {
        var query = DonCuaToi().OrderByDescending(d => d.NgayDat).ThenByDescending(d => d.MaDonHang)
            .Select(d => new DonHangTomTatViewModel(d.MaDonHang, d.NgayDat, d.TongTien, d.TrangThai, d.ChiTiets.Count));
        return View(await PhanTrangViewModel<DonHangTomTatViewModel>.TaoAsync(query, trang));
    }

    [HttpGet("don-hang/{id:int}")]
    public async Task<IActionResult> ChiTiet(int id)
    {
        var don = await DonCuaToi().Include(d => d.ChiTiets).ThenInclude(c => c.SanPham)
            .SingleOrDefaultAsync(d => d.MaDonHang == id);
        return don is null ? KhongTimThay() : View(new DonHangChiTietViewModel(don));
    }

    [HttpPost("don-hang/{id:int}/huy")]
    public async Task<IActionResult> Huy(int id)
    {
        var query = DonCuaToi().Where(d => d.MaDonHang == id);
        var ngay = DateTime.Now;
        var daHuy = await query.Where(d => d.TrangThai == TrangThai.ChoXacNhan)
            .ExecuteUpdateAsync(u => u.SetProperty(d => d.TrangThai, TrangThai.DaHuy)
                .SetProperty(d => d.NgayCapNhat, ngay));

        if (daHuy == 0 && !await query.AnyAsync()) return KhongTimThay();
        this.ThongBao(daHuy > 0 ? 24 : 25);
        return RedirectToAction(nameof(ChiTiet), new { id });
    }

    private IQueryable<DonHang> DonCuaToi()
    {
        var id = User.MaNguoiDung();
        return db.DonHangs.AsNoTracking().Where(d => d.MaNguoiDung == id);
    }

    private IActionResult KhongTimThay()
    {
        this.ThongBao(23);
        return RedirectToAction(nameof(Index));
    }

    private IActionResult VeGioHang(bool daLoai)
    {
        this.ThongBao(daLoai ? 19 : 18);
        return RedirectToAction("Index", "GioHang");
    }
}
