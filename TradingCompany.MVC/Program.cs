using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using TradingCompany.BLL;
using TradingCompany.DAL;
using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Repositories;
using TradingCompany.MVC.Mapping;

var builder = WebApplication.CreateBuilder(args);
// Composition root: контролери залежать від інтерфейсів, а не від PostgreSQL.
var cs = DatabaseSettings.GetConnectionString("TRADINGCOMPANY_MVC_DB");
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IUserStore>(new UserStore(cs));
builder.Services.AddSingleton<IWarehouseStore>(new WarehouseStore(cs));
builder.Services.AddScoped<IAuthService, AuthService>();
// Сесія створюється окремо для кожного HTTP-запиту з підписаної cookie.
builder.Services.AddScoped<Session>(sp => {
    var user = sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.User;
    int.TryParse(user?.FindFirstValue(ClaimTypes.NameIdentifier), out int id);
    return new Session(id, user?.Identity?.Name ?? "", user?.FindFirstValue(ClaimTypes.Role) ?? "");
});
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddAutoMapper(cfg => { var key = builder.Configuration["AUTOMAPPER_LICENSE_KEY"]; if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key; }, typeof(WarehouseProfile));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/Denied";
    o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.ExpireTimeSpan = TimeSpan.FromHours(2);
});
builder.Services.AddAuthorization();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
