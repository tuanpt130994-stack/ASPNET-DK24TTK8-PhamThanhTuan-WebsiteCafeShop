namespace CafeShop.Services;

public class KhoaGioHangMiddleware(RequestDelegate next)
{
    // Session của ASP.NET Core ghi toàn bộ giỏ khi kết thúc request.
    private readonly SemaphoreSlim[] khoa = Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1)).ToArray();

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        if (!(path.StartsWithSegments("/gio-hang") || path.Equals("/dat-hang") || path.Equals("/dang-xuat")) ||
            !context.Request.Cookies.TryGetValue(GioHangCookie.Ten, out var cookie))
        {
            await next(context);
            return;
        }

        var gate = khoa[(StringComparer.Ordinal.GetHashCode(cookie) & int.MaxValue) % khoa.Length];
        await gate.WaitAsync(context.RequestAborted);
        try
        {
            await next(context);
        }
        finally
        {
            gate.Release();
        }
    }
}

public static class GioHangCookie
{
    public const string Ten = "CafeShop.Session";
}
