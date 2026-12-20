using System.Text;
using BCryptHash = BCrypt.Net.BCrypt;

namespace CafeShop.Helpers;

public static class MatKhau
{
    // BCrypt trực tiếp giới hạn 72 byte. Dùng tiền băm cho mật khẩu Unicode dài.
    public static string Bam(string giaTri) => Encoding.UTF8.GetByteCount(giaTri) > 72
        ? BCryptHash.EnhancedHashPassword(giaTri)
        : BCryptHash.HashPassword(giaTri);

    public static bool KiemTra(string giaTri, string maBam)
    {
        if (giaTri.Length > 50)
            return false;

        return Encoding.UTF8.GetByteCount(giaTri) > 72
            ? BCryptHash.EnhancedVerify(giaTri, maBam)
            : BCryptHash.Verify(giaTri, maBam);
    }
}
