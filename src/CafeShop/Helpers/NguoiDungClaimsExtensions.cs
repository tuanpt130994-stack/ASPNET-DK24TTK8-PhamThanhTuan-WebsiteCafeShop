using System.Globalization;
using System.Security.Claims;

namespace CafeShop.Helpers;

public static class NguoiDungClaimsExtensions
{
    public static int MaNguoiDung(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);
}
