using CafeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeShop.Data;

public class CafeDbContext(DbContextOptions<CafeDbContext> options) : DbContext(options)
{
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<DanhMuc> DanhMucs => Set<DanhMuc>();
    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<DonHang> DonHangs => Set<DonHang>();
    public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<NguoiDung>(e =>
        {
            e.ToTable("NguoiDung", t => t.HasCheckConstraint("CK_NguoiDung_VaiTro", "[VaiTro] IN ('Admin','KhachHang')"));
            e.HasIndex(x => x.Email).IsUnique().HasDatabaseName("UX_NguoiDung_Email");
        });
        mb.Entity<DanhMuc>(e =>
        {
            e.ToTable("DanhMuc");
            e.HasIndex(x => x.TenDanhMuc).IsUnique().HasDatabaseName("UX_DanhMuc_TenDanhMuc");
        });
        mb.Entity<SanPham>(e =>
        {
            e.ToTable("SanPham", t => t.HasCheckConstraint("CK_SanPham_Gia", "[Gia] > 0"));
            e.HasOne(x => x.DanhMuc).WithMany(x => x.SanPhams)
                .HasForeignKey(x => x.MaDanhMuc).OnDelete(DeleteBehavior.NoAction);
        });
        mb.Entity<DonHang>(e =>
        {
            e.ToTable("DonHang", t =>
            {
                t.HasCheckConstraint("CK_DonHang_TongTien", "[TongTien] >= 0");
                t.HasCheckConstraint("CK_DonHang_TrangThai", "[TrangThai] IN (0,1,2,3)");
            });
            e.HasOne(x => x.NguoiDung).WithMany(x => x.DonHangs)
                .HasForeignKey(x => x.MaNguoiDung).OnDelete(DeleteBehavior.NoAction);
            e.HasIndex(x => x.TrangThai);
        });
        mb.Entity<ChiTietDonHang>(e =>
        {
            e.ToTable("ChiTietDonHang", t =>
            {
                t.HasCheckConstraint("CK_ChiTiet_SoLuong", "[SoLuong] BETWEEN 1 AND 99");
                t.HasCheckConstraint("CK_ChiTiet_DonGia", "[DonGia] > 0");
            });
            e.HasOne(x => x.DonHang).WithMany(x => x.ChiTiets)
                .HasForeignKey(x => x.MaDonHang).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.SanPham).WithMany()
                .HasForeignKey(x => x.MaSanPham).OnDelete(DeleteBehavior.NoAction);
            e.HasIndex(x => new { x.MaDonHang, x.MaSanPham }).IsUnique()
                .HasDatabaseName("UX_ChiTietDonHang_MaDonHang_MaSanPham");
        });
    }
}
