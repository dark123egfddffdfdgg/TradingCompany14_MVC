using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using TradingCompany.BLL;
using TradingCompany.DAL.Models;
using TradingCompany.MVC.Controllers;
using TradingCompany.MVC.Mapping;
using TradingCompany.MVC.Models;
using Xunit;
namespace TradingCompany.MVC.Tests;
public class ControllerTests
{
    private static IMapper Mapper() => new MapperConfiguration(c => c.AddProfile<WarehouseProfile>(), NullLoggerFactory.Instance).CreateMapper();
    private sealed class FakeWarehouse : IWarehouseService
    {
        public int Saves; public OrderDraft? Saved; public bool Missing;
        public List<Product> SearchProducts(string text, string sortBy, bool descending) => [new Product { Id = 1, Name = "Кава", Sku = "SKU-001", UnitPrice = 33.5m, StockQuantity = 7 }];
        public List<Supplier> GetSuppliers() => [new Supplier { Id = 1, Name = "Постачальник" }];
        public List<OrderSummary> GetActiveOrders() => [new(7, 1, "Постачальник", new DateOnly(2026, 12, 3), "Draft", 33.5m)];
        public OrderDraft GetActiveOrder(int id) => Missing ? throw new InvalidOperationException() : new(id, 1, new DateOnly(2026, 12, 3), "Draft", [new(1, "Кава", 1, 33.5m)]);
        public int SaveOrder(OrderDraft order) { Saves++; Saved = order; return 7; }
    }
    private static OrdersController Orders(FakeWarehouse f) { var c = new OrdersController(f, Mapper()); c.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(new DefaultHttpContext(), new FakeTempData()); return c; }
    private sealed class FakeTempData : Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider { public IDictionary<string, object> LoadTempData(HttpContext c) => new Dictionary<string, object>(); public void SaveTempData(HttpContext c, IDictionary<string, object> v) { } }
    private static OrderEditVm Valid() => new() { SupplierId = 1, Date = new DateOnly(2026, 12, 3), Lines = [new() { ProductId = 1, Quantity = 2, UnitPrice = 33.5m }] };
    [Fact] public void ProductsMapsDtoToViewModel() { var r = Assert.IsType<ViewResult>(new ProductsController(new FakeWarehouse(), Mapper()).Index("кава", "price", true)); var m = Assert.IsType<ProductsVm>(r.Model); Assert.Equal("Кава", Assert.Single(m.Items).Name); Assert.True(m.Descending); }
    [Fact] public void InvalidSortReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(new ProductsController(new FakeWarehouse(), Mapper()).Index("", "wrong"));
    [Fact] public void ActiveOrdersMapped() { var r = Assert.IsType<ViewResult>(Orders(new()).Index()); Assert.Equal(7, Assert.Single(Assert.IsType<List<OrderSummaryVm>>(r.Model)).Id); }
    [Fact] public void CreateFormHasCatalog() { var r = Assert.IsType<ViewResult>(Orders(new()).Create()); Assert.Single(Assert.IsType<OrderEditVm>(r.Model).Suppliers); }
    [Fact] public void EditLoadsLines() { var r = Assert.IsType<ViewResult>(Orders(new()).Edit(7)); Assert.Equal(1, Assert.Single(Assert.IsType<OrderEditVm>(r.Model).Lines).ProductId); }
    [Fact] public void MissingOrderReturns404() => Assert.IsType<NotFoundResult>(Orders(new() { Missing = true }).Edit(7));
    [Fact] public void ValidCreateSavesAndRedirects() { var f = new FakeWarehouse(); var r = Assert.IsType<RedirectToActionResult>(Orders(f).Create(Valid())); Assert.Equal("Index", r.ActionName); Assert.Equal(1, f.Saves); Assert.Equal(67m, f.Saved!.Lines[0].Total); }
    [Fact] public void InvalidModelDoesNotSave() { var f = new FakeWarehouse(); var c = Orders(f); c.ModelState.AddModelError("SupplierId", "Оберіть постачальника"); Assert.IsType<ViewResult>(c.Create(Valid())); Assert.Equal(0, f.Saves); }
    [Fact] public void EditRejectsMismatchedId() => Assert.IsType<BadRequestResult>(Orders(new()).Edit(7, Valid()));
    [Fact] public void ValidEditSaves() { var f = new FakeWarehouse(); var m = Valid(); m.Id = 7; Assert.IsType<RedirectToActionResult>(Orders(f).Edit(7, m)); Assert.Equal(7, f.Saved!.Id); }
    [Theory][InlineData(typeof(ProductsController))][InlineData(typeof(OrdersController))] public void ControllerRequiresManagerRole(Type type) { var a = Assert.Single(type.GetCustomAttributes(typeof(AuthorizeAttribute), true)); Assert.Equal(AuthService.ManagerRole, ((AuthorizeAttribute)a).Roles); }
    private sealed class FakeAuth : IAuthService { public Session Login(string login, string password) => password == "valid" ? new(2, login, "Viewer") : throw new UnauthorizedAccessException(); }
    [Fact] public async Task WrongPasswordReturnsView() { var c = new AccountController(new FakeAuth()); Assert.IsType<ViewResult>(await c.Login(new LoginVm { Login = "viewer", Password = "wrong" })); Assert.False(c.ModelState.IsValid); }
    [Fact] public async Task InvalidLoginModelReturnsView() { var c = new AccountController(new FakeAuth()); c.ModelState.AddModelError("Login", "Required"); Assert.IsType<ViewResult>(await c.Login(new LoginVm())); }
    private sealed class FakeAuthentication : IAuthenticationService
    {
        public ClaimsPrincipal? Principal; public bool SignedOut;
        public Task SignInAsync(HttpContext c, string? s, ClaimsPrincipal p, AuthenticationProperties? a) { Principal = p; return Task.CompletedTask; }
        public Task SignOutAsync(HttpContext c, string? s, AuthenticationProperties? a) { SignedOut = true; return Task.CompletedTask; }
        public Task<AuthenticateResult> AuthenticateAsync(HttpContext c, string? s) => Task.FromResult(AuthenticateResult.NoResult());
        public Task ChallengeAsync(HttpContext c, string? s, AuthenticationProperties? a) => Task.CompletedTask;
        public Task ForbidAsync(HttpContext c, string? s, AuthenticationProperties? a) => Task.CompletedTask;
    }
    // Тестова реалізація URL helper: маршрути не виконуються у модульному тесті.
    private sealed class FakeUrlHelper(ActionContext context) : IUrlHelper
    {
        public ActionContext ActionContext => context;
        public string? Action(UrlActionContext actionContext) => throw new NotSupportedException();
        public string? Content(string? contentPath) => throw new NotSupportedException();
        public bool IsLocalUrl(string? url) => throw new NotSupportedException();
        public string? Link(string? routeName, object? values) => throw new NotSupportedException();
        public string? RouteUrl(UrlRouteContext routeContext) => throw new NotSupportedException();
    }

    private static AccountController CreateAccountController(IServiceProvider services)
    {
        var http = new DefaultHttpContext { RequestServices = services };
        var context = new ControllerContext(new ActionContext(
            http, new RouteData(), new ControllerActionDescriptor()));
        return new AccountController(new FakeAuth())
        {
            ControllerContext = context,
            Url = new FakeUrlHelper(context)
        };
    }

    [Fact]
    public async Task ViewerCanLoginWithViewerClaim()
    {
        var auth = new FakeAuthentication();
        using var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(auth)
            .BuildServiceProvider();
        var c = CreateAccountController(services);
        var result = Assert.IsType<RedirectToActionResult>(await c.Login(
            new LoginVm { Login = "viewer", Password = "valid" }));
        Assert.Equal("Index", result.ActionName);
        Assert.Equal("Home", result.ControllerName);
        Assert.NotNull(auth.Principal);
        Assert.True(auth.Principal!.IsInRole("Viewer"));
        Assert.False(auth.Principal.IsInRole(AuthService.ManagerRole));
    }

    [Fact]
    public async Task LogoutClearsAuthentication()
    {
        var auth = new FakeAuthentication();
        using var services = new ServiceCollection()
            .AddSingleton<IAuthenticationService>(auth)
            .BuildServiceProvider();
        var c = CreateAccountController(services);
        var result = Assert.IsType<RedirectToActionResult>(await c.Logout());
        Assert.Equal("Login", result.ActionName);
        Assert.True(auth.SignedOut);
    }
}
