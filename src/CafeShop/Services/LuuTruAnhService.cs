namespace CafeShop.Services;

public class LuuTruAnhService(IWebHostEnvironment env, ILogger<LuuTruAnhService> log)
{
    private const long DungLuongToiDa = 2 * 1024 * 1024;
    private const string LoiDinhDang = "Ảnh chỉ chấp nhận định dạng JPG, PNG, WEBP.";
    private readonly string thuMuc = Path.Combine(env.WebRootPath, "uploads", "sanpham");

    public static async Task<string?> KiemTraAsync(IFormFile file)
    {
        if (file.Length > DungLuongToiDa) return "Ảnh không được vượt quá 2MB.";

        var duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (duoi is not (".jpg" or ".jpeg" or ".png" or ".webp")) return LoiDinhDang;

        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var soByte = await stream.ReadAtLeastAsync(header, header.Length, false);
        var hopLe = duoi switch
        {
            ".jpg" or ".jpeg" => soByte >= 3 && header.AsSpan().StartsWith(new byte[] { 0xff, 0xd8, 0xff }),
            ".png" => soByte >= 8 && header.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".webp" => soByte == 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                       header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
        return hopLe ? null : LoiDinhDang;
    }

    public async Task<string> LuuAsync(IFormFile file)
    {
        Directory.CreateDirectory(thuMuc);
        var ten = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        var stream = new FileStream(Path.Combine(thuMuc, ten), FileMode.CreateNew);
        try
        {
            await using (stream)
            {
                await file.CopyToAsync(stream);
            }
            return ten;
        }
        catch
        {
            Xoa(ten);
            throw;
        }
    }

    public void Xoa(string? ten)
    {
        if (string.IsNullOrEmpty(ten)) return;

        try
        {
            File.Delete(Path.Combine(thuMuc, Path.GetFileName(ten)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.LogWarning(ex, "Không thể xóa ảnh sản phẩm {TenAnh}.", ten);
        }
    }
}
