using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingCompany.BLL;
using TradingCompany.MVC.Models;
namespace TradingCompany.MVC.Controllers;
public class AccountController(IAuthService auth) : Controller {
    [AllowAnonymous, HttpGet] public IActionResult Login()=>View(new LoginVm());
    [AllowAnonymous, HttpPost] public async Task<IActionResult> Login(LoginVm model) {
        if (!ModelState.IsValid) return View(model);
        Session session;
        try { session=auth.Login(model.Login,model.Password); }
        catch (Exception ex) when (ex is ArgumentException or UnauthorizedAccessException) {
            ModelState.AddModelError("", "Невірний логін або пароль."); return View(model);
        }
        // Роль отримуємо лише з перевіреного облікового запису, не з форми.
        var claims=new[] {new Claim(ClaimTypes.NameIdentifier,session.UserId.ToString()),new Claim(ClaimTypes.Name,session.Login),new Claim(ClaimTypes.Role,session.Role)};
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToAction("Index","Home");
    }
    [Authorize, HttpPost] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return RedirectToAction(nameof(Login)); }
    [Authorize, HttpGet] public IActionResult Denied() { Response.StatusCode=403; return View(); }
}
