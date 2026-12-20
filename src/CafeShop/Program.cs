using System.Globalization;
using System.Security.Claims;
using CafeShop.Data;
using CafeShop.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CafeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MacDinh"))
        .UseSeeding((db, _) => DbInitializer.SeedAsync((CafeDbContext)db, builder.Environment, CancellationToken.None).GetAwaiter().GetResult())
        .UseAsyncSeeding((db, _, ct) => DbInitializer.SeedAsync((CafeDbContext)db, builder.Environment, ct)));

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    var p = options.ModelBindingMessageProvider;
    p.SetValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    p.SetAttemptedValueIsInvalidAccessor((v, truong) => $"Giá trị '{v}' không hợp lệ cho {truong}.");
    p.SetNonPropertyAttemptedValueIsInvalidAccessor(v => $"Giá trị '{v}' không hợp lệ.");
    p.SetUnknownValueIsInvalidAccessor(truong => $"Giá trị của {truong} không hợp lệ.");
    p.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Giá trị không hợp lệ.");
    p.SetValueMustBeANumberAccessor(truong => $"{truong} phải là một số hợp lệ.");
    p.SetNonPropertyValueMustBeANumberAccessor(() => "Vui lòng nhập số hợp lệ.");
    p.SetMissingBindRequiredValueAccessor(truong => $"Vui lòng nhập {truong}.");
    p.SetMissingKeyOrValueAccessor(() => "Vui lòng nhập giá trị.");
    p.SetMissingRequestBodyRequiredValueAccessor(() => "Vui lòng nhập dữ liệu.");
    p.SetValueMustNotBeNullAccessor(_ => "Vui lòng nhập giá trị.");
});
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/dang-nhap";
        options.AccessDeniedPath = "/khong-co-quyen";
        options.Cookie.Name = "CafeShop.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        options.Events.OnValidatePrincipal = async context =>
        {
            var idText = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var db = context.HttpContext.RequestServices.GetRequiredService<CafeDbContext>();
            var conHoatDong = int.TryParse(idText, out var id) &&
                await db.NguoiDungs.AsNoTracking().AnyAsync(n => n.MaNguoiDung == id && n.TrangThai);
            if (!conHoatDong)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.Name = GioHangCookie.Ten;
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<GioHangService>();
builder.Services.AddScoped<LuuTruAnhService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/loi/500");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/loi/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context => context.Context.Response.Headers.XContentTypeOptions = "nosniff"
});

var viVN = new CultureInfo("vi-VN");
app.UseRouting();
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(viVN),
    SupportedCultures = [viVN],
    SupportedUICultures = [viVN]
});

app.UseMiddleware<KhoaGioHangMiddleware>();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CafeDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();
