using System.Globalization;
using System.Security.Claims;
using CafeShop.Data;
using CafeShop.Helpers;
using CafeShop.Models;
using CafeShop.ViewModels.TaiKhoan;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Controllers;

public class TaiKhoanController(CafeDbContext db) : Controller
{
    [AllowAnonymous, HttpGet("dang-ky")]
    public IActionResult DangKy() => DaDangNhap ? VeTrangChuKhiDaDangNhap() : View(new DangKyViewModel());

    [AllowAnonymous, HttpPost("dang-ky")]
    public async Task<IActionResult> DangKy(DangKyViewModel vm)
    {
        if (DaDangNhap) return VeTrangChuKhiDaDangNhap();
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.ToLowerInvariant();
        if (await db.NguoiDungs.AnyAsync(n => n.Email == email))
            return EmailDaDangKy(vm);

        db.NguoiDungs.Add(new NguoiDung
        {
            HoTen = vm.HoTen, Email = email, SoDienThoai = vm.SoDienThoai,
            MatKhauHash = MatKhau.Bam(vm.MatKhau)
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return EmailDaDangKy(vm);
        }

        this.ThongBao(1);
        return RedirectToAction(nameof(DangNhap));
    }

    [AllowAnonymous, HttpGet("dang-nhap")]
    public IActionResult DangNhap(string? returnUrl)
    {
        if (DaDangNhap) return VeTrangChuKhiDaDangNhap();
        if (!string.IsNullOrEmpty(returnUrl)) this.ThongBao(6);
        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost("dang-nhap")]
    public async Task<IActionResult> DangNhap(DangNhapViewModel vm)
    {
        if (DaDangNhap) return VeTrangChuKhiDaDangNhap();
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.ToLowerInvariant();
        var nd = await db.NguoiDungs.AsNoTracking().SingleOrDefaultAsync(n => n.Email == email);
        if (nd is null || !MatKhau.KiemTra(vm.MatKhau, nd.MatKhauHash))
        {
            this.ThongBao(3);
            return View(vm);
        }

        if (!nd.TrangThai)
        {
            this.ThongBao(4);
            return View(vm);
        }

        await DangNhapCookieAsync(nd);
        this.ThongBao(2, nd.HoTen);
        if (nd.VaiTro == HangSo.VaiTro.Admin) return RedirectToAction("Index", "AdminDashboard");
        if (Url.IsLocalUrl(vm.ReturnUrl)) return LocalRedirect(vm.ReturnUrl!);
        return RedirectToAction("Index", "TrangChu");
    }

    [Authorize, HttpPost("dang-xuat")]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        this.ThongBao(5);
        return RedirectToAction("Index", "TrangChu");
    }

    [AllowAnonymous, HttpGet("quen-mat-khau")]
    public IActionResult QuenMatKhau() => DaDangNhap ? VeTrangChuKhiDaDangNhap() : View(new QuenMatKhauViewModel());

    [AllowAnonymous, HttpPost("quen-mat-khau")]
    public async Task<IActionResult> QuenMatKhau(QuenMatKhauViewModel vm)
    {
        if (DaDangNhap) return VeTrangChuKhiDaDangNhap();
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.ToLowerInvariant();
        var nd = await db.NguoiDungs.SingleOrDefaultAsync(n => n.Email == email &&
            n.SoDienThoai == vm.SoDienThoai && n.VaiTro == HangSo.VaiTro.KhachHang);
        if (nd is null)
        {
            this.ThongBao(10);
            return View(vm);
        }

        nd.MatKhauHash = MatKhau.Bam(vm.MatKhauMoi);
        await db.SaveChangesAsync();
        this.ThongBao(9);
        return RedirectToAction(nameof(DangNhap));
    }

    [Authorize, HttpGet("doi-mat-khau")]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

    [Authorize, HttpPost("doi-mat-khau")]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var nd = await db.NguoiDungs.FindAsync(User.MaNguoiDung());
        if (nd is null) return Challenge();

        if (!MatKhau.KiemTra(vm.MatKhauHienTai, nd.MatKhauHash))
            ModelState.AddModelError(nameof(vm.MatKhauHienTai), "Mật khẩu hiện tại không đúng.");
        else if (vm.MatKhauHienTai == vm.MatKhauMoi)
            ModelState.AddModelError(nameof(vm.MatKhauMoi), "Mật khẩu mới phải khác mật khẩu hiện tại.");

        if (!ModelState.IsValid) return View(vm);

        nd.MatKhauHash = MatKhau.Bam(vm.MatKhauMoi);
        await db.SaveChangesAsync();
        this.ThongBao(11);
        return RedirectToAction(nameof(HoSo));
    }

    [Authorize, HttpGet("ho-so")]
    public async Task<IActionResult> HoSo()
    {
        var id = User.MaNguoiDung();
        var vm = await db.NguoiDungs.AsNoTracking().Where(n => n.MaNguoiDung == id)
            .Select(n => new HoSoViewModel { HoTen = n.HoTen, Email = n.Email, SoDienThoai = n.SoDienThoai, DiaChi = n.DiaChi })
            .SingleOrDefaultAsync();
        return vm is null ? Challenge() : View(vm);
    }

    [Authorize, HttpPost("ho-so")]
    public async Task<IActionResult> HoSo(HoSoViewModel vm)
    {
        var nd = await db.NguoiDungs.FindAsync(User.MaNguoiDung());
        if (nd is null) return Challenge();

        ModelState.Remove(nameof(vm.Email));
        vm.Email = nd.Email;
        if (!ModelState.IsValid) return View(vm);

        nd.HoTen = vm.HoTen;
        nd.SoDienThoai = vm.SoDienThoai;
        nd.DiaChi = vm.DiaChi?.Trim();
        await db.SaveChangesAsync();
        await DangNhapCookieAsync(nd);
        this.ThongBao(12);
        return RedirectToAction(nameof(HoSo));
    }

    [AllowAnonymous, HttpGet("khong-co-quyen")]
    public IActionResult KhongCoQuyen()
    {
        this.ThongBao(7);
        return RedirectToAction("Index", "TrangChu");
    }

    private bool DaDangNhap => User.Identity?.IsAuthenticated == true;

    private IActionResult VeTrangChuKhiDaDangNhap()
    {
        this.ThongBao(8);
        return RedirectToAction("Index", "TrangChu");
    }

    private IActionResult EmailDaDangKy(DangKyViewModel vm)
    {
        ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký.");
        return View(nameof(DangKy), vm);
    }

    private Task DangNhapCookieAsync(NguoiDung nd)
    {
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, nd.MaNguoiDung.ToString(CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, nd.HoTen),
            new(ClaimTypes.Email, nd.Email),
            new(ClaimTypes.Role, nd.VaiTro)
        ];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, scheme));
        return HttpContext.SignInAsync(scheme, principal, new AuthenticationProperties { IsPersistent = false });
    }
}
