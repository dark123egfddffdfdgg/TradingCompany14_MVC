using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingCompany.BLL;
using TradingCompany.DAL.Models;
using TradingCompany.MVC.Models;
namespace TradingCompany.MVC.Controllers;
[Authorize(Roles=AuthService.ManagerRole)]
public class OrdersController(IWarehouseService service,IMapper mapper):Controller {
    [HttpGet] public IActionResult Index()=>View(mapper.Map<List<OrderSummaryVm>>(service.GetActiveOrders()));
    [HttpGet] public IActionResult Create()=>Editor(new OrderEditVm {Lines=[new LineVm()]});
    [HttpGet] public IActionResult Edit(int id) {
        try { return Editor(mapper.Map<OrderEditVm>(service.GetActiveOrder(id))); }
        catch (InvalidOperationException) { return NotFound(); }
    }
    [HttpPost] public IActionResult Create(OrderEditVm model) { model.Id=0; return Save(model); }
    [HttpPost] public IActionResult Edit(int id,OrderEditVm model) {
        if (id<=0 || id!=model.Id) return BadRequest(); return Save(model);
    }
    private IActionResult Save(OrderEditVm model) {
        if (ModelState.IsValid) {
            try { service.SaveOrder(mapper.Map<OrderDraft>(model)); TempData["Message"]="Замовлення збережено"; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException) { ModelState.AddModelError("",ex.Message); }
            catch (Npgsql.PostgresException) { ModelState.AddModelError("","Не вдалося зберегти: перевірте постачальника, товари та обмеження БД."); }
        }
        return Editor(model);
    }
    private ViewResult Editor(OrderEditVm model) {
        model.Suppliers=service.GetSuppliers();
        model.Products=mapper.Map<List<ProductVm>>(mapper.Map<List<ProductDto>>(service.SearchProducts("","name",false)));
        return View("Editor",model);
    }
}
