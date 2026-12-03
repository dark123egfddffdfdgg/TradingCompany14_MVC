using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingCompany.BLL;
using TradingCompany.MVC.Models;
namespace TradingCompany.MVC.Controllers;
[Authorize(Roles=AuthService.ManagerRole)]
public class ProductsController(IWarehouseService service,IMapper mapper):Controller {
    [HttpGet] public IActionResult Index(string? text,string sortBy="id",bool descending=false) {
        if (sortBy is not ("id" or "name" or "price" or "stock")) return BadRequest("Невідоме сортування");
        var dto=mapper.Map<List<ProductDto>>(service.SearchProducts(text??"",sortBy,descending));
        return View(new ProductsVm {Text=text??"",SortBy=sortBy,Descending=descending,Items=mapper.Map<List<ProductVm>>(dto)});
    }
}
