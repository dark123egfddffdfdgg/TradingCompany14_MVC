using AutoMapper;
using TradingCompany.DAL.Models;
using TradingCompany.MVC.Models;
namespace TradingCompany.MVC.Mapping;
public class WarehouseProfile : Profile {
    public WarehouseProfile() {
        CreateMap<Product, ProductDto>();
        CreateMap<ProductDto, ProductVm>();
        CreateMap<OrderSummary, OrderSummaryVm>();
        CreateMap<OrderLine, LineVm>();
        CreateMap<LineVm, OrderLine>().ConvertUsing(x => new OrderLine(x.ProductId, "", x.Quantity, x.UnitPrice));
        CreateMap<OrderDraft, OrderEditVm>().ForMember(x=>x.Suppliers,o=>o.Ignore()).ForMember(x=>x.Products,o=>o.Ignore());
        // Назви товарів не приймаємо від браузера: у БД зберігаються лише їх ID.
        CreateMap<OrderEditVm, OrderDraft>().ConvertUsing((x,_,ctx)=>new OrderDraft(x.Id,x.SupplierId,x.Date,x.Status,ctx.Mapper.Map<List<OrderLine>>(x.Lines)));
    }
}
