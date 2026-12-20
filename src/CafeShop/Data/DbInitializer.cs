using CafeShop.Models;
using Microsoft.EntityFrameworkCore;
using BCryptHash = BCrypt.Net.BCrypt;

namespace CafeShop.Data;

public static class DbInitializer
{
    private sealed record SanPhamMau(string DanhMuc, string Ten, decimal Gia, string MoTa, string Anh);

    private static readonly SanPhamMau[] DanhSachMau =
    [
        new("Cà phê", "Cà phê đen đá", 25000, "Cà phê phin đậm vị, dùng cùng đá.", "mau-ca-phe-den-da.webp"),
        new("Cà phê", "Cà phê sữa đá", 29000, "Cà phê phin hòa cùng sữa đặc, cân bằng giữa đắng và ngọt.", "mau-ca-phe-sua-da.webp"),
        new("Cà phê", "Bạc xỉu", 32000, "Sữa béo nhẹ với một lớp cà phê phin thơm.", "mau-bac-xiu.webp"),
        new("Cà phê", "Cappuccino", 45000, "Espresso kết hợp sữa nóng và lớp bọt sữa mịn.", "mau-cappuccino.webp"),
        new("Trà", "Trà đào cam sả", 39000, "Trà thơm hương sả, kết hợp đào và cam.", "mau-tra-dao-cam-sa.webp"),
        new("Trà", "Trà vải", 35000, "Trà mát nhẹ với vị ngọt thanh của vải.", "mau-tra-vai.webp"),
        new("Nước ép - Sinh tố", "Nước cam ép", 35000, "Nước cam ép có vị chua ngọt tự nhiên.", "mau-nuoc-cam-ep.webp"),
        new("Nước ép - Sinh tố", "Sinh tố bơ", 42000, "Bơ xay cùng sữa, sánh mịn và béo nhẹ.", "mau-sinh-to-bo.webp"),
        new("Cà phê đóng gói", "Cà phê rang xay Robusta 250g", 85000, "Bột cà phê Robusta rang xay, phù hợp để pha phin.", "mau-ca-phe-robusta-250g.webp"),
        new("Cà phê đóng gói", "Cà phê hòa tan 3in1 (hộp 20 gói)", 60000, "Cà phê hòa tan pha sẵn với đường và sữa, hộp 20 gói.", "mau-ca-phe-hoa-tan-3in1.webp")
    ];

    public static async Task SeedAsync(CafeDbContext db, IWebHostEnvironment env, CancellationToken cancellationToken)
    {
        if (!await db.NguoiDungs.AnyAsync(cancellationToken))
        {
            db.NguoiDungs.AddRange(
                new NguoiDung
                {
                    HoTen = "Quản trị viên", Email = "admin@cafe.vn", SoDienThoai = "0900000000",
                    MatKhauHash = BCryptHash.HashPassword("Admin@123"), VaiTro = HangSo.VaiTro.Admin
                },
                new NguoiDung
                {
                    HoTen = "Nguyễn Văn A", Email = "khach@cafe.vn", SoDienThoai = "0912345678",
                    MatKhauHash = BCryptHash.HashPassword("Khach@123")
                });
        }

        List<SanPham> sanPhams;
        if (!await db.DanhMucs.AnyAsync(cancellationToken))
        {
            DanhMuc[] danhMucs =
            [
                new() { TenDanhMuc = "Cà phê", MoTa = "Cà phê pha sẵn: đen, sữa, bạc xỉu, cappuccino" },
                new() { TenDanhMuc = "Trà", MoTa = "Các loại trà trái cây, trà vải, trà đào" },
                new() { TenDanhMuc = "Nước ép - Sinh tố", MoTa = "Nước ép và sinh tố trái cây tươi" },
                new() { TenDanhMuc = "Cà phê đóng gói", MoTa = "Cà phê hạt, bột rang xay, hòa tan" }
            ];
            var danhMucTheoTen = danhMucs.ToDictionary(d => d.TenDanhMuc, StringComparer.Ordinal);
            sanPhams = DanhSachMau.Select(mau => new SanPham
            {
                DanhMuc = danhMucTheoTen[mau.DanhMuc], TenSanPham = mau.Ten, Gia = mau.Gia, MoTa = mau.MoTa
            }).ToList();
            db.DanhMucs.AddRange(danhMucs);
            db.SanPhams.AddRange(sanPhams);
        }
        else
        {
            var tenMau = DanhSachMau.Select(m => m.Ten).ToArray();
            sanPhams = await db.SanPhams.Include(s => s.DanhMuc)
                .Where(s => tenMau.Contains(s.TenSanPham))
                .OrderBy(s => s.MaSanPham)
                .ToListAsync(cancellationToken);
        }

        foreach (var mau in DanhSachMau)
        {
            var sanPham = sanPhams.FirstOrDefault(s => s.TenSanPham == mau.Ten && s.DanhMuc.TenDanhMuc == mau.DanhMuc);
            if (sanPham is null || (!string.IsNullOrEmpty(sanPham.HinhAnh) && sanPham.HinhAnh != mau.Anh))
                continue;

            SaoChepAnhMau(env, mau.Anh);
            sanPham.HinhAnh = mau.Anh;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static void SaoChepAnhMau(IWebHostEnvironment env, string tenAnh)
    {
        var thuMuc = Path.Combine(env.WebRootPath, "uploads", "sanpham");
        var dich = Path.Combine(thuMuc, tenAnh);
        if (File.Exists(dich)) return;

        Directory.CreateDirectory(thuMuc);
        var nguon = Path.Combine(env.ContentRootPath, "Data", "AnhMau", tenAnh);
        var tam = Path.Combine(thuMuc, $"{Guid.NewGuid():N}.tmp");
        try
        {
            File.Copy(nguon, tam);
            try
            {
                File.Move(tam, dich);
            }
            catch (IOException) when (File.Exists(dich))
            {
                // Một tiến trình dùng chung thư mục đã chép ảnh mẫu này.
            }
        }
        finally
        {
            File.Delete(tam);
        }
    }
}
