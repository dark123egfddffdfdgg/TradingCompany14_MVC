using TradingCompany.BLL;
using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Models;
using Xunit;
namespace TradingCompany.BLL.Tests;

public class WarehouseServiceTests
{
    private sealed class FakeStore : IWarehouseStore
    {
        public int Saves {get;private set;}
        public OrderDraft? LastOrder {get;private set;}
        public OrderDraft? Existing {get;set;}
        public (string Text,string Sort,bool Desc)? SearchArgs {get;private set;}
        public List<Product> SearchProducts(string text,string sortBy,bool descending) { SearchArgs=(text,sortBy,descending); return []; }
        public List<Supplier> GetSuppliers()=>[];
        public List<OrderSummary> GetActiveOrders()=>[];
        public OrderDraft? GetOrder(int id)=>Existing?.Id==id?Existing:null;
        public int SaveOrder(OrderDraft order) { Saves++; LastOrder=order; return order.Id==0?99:order.Id; }
    }
    private readonly FakeStore _store=new();
    private WarehouseService Manager=>new(_store,new Session(1,"manager","WarehouseManager"));
    private static OrderDraft ValidOrder()=>new(0,1,new DateOnly(2026,11,29),"Draft",[new(1,"Кава",3,33.5m)]);
    [Fact] public void ManagerCanSearch() { Manager.SearchProducts(" чай ","price",true); Assert.True(_store.SearchArgs.HasValue); Assert.Equal(("чай","price",true),_store.SearchArgs.Value); }
    [Fact] public void BadSortRejected() => Assert.Throws<ArgumentException>(()=>Manager.SearchProducts("","invalid",false));
    [Fact] public void ViewerCannotSearch() { var service=new WarehouseService(_store,new Session(2,"viewer","Viewer")); Assert.Throws<UnauthorizedAccessException>(()=>service.SearchProducts("","id",false)); Assert.Null(_store.SearchArgs); }
    [Fact] public void ViewerCannotSave() { var service=new WarehouseService(_store,new Session(2,"viewer","Viewer")); Assert.Throws<UnauthorizedAccessException>(()=>service.SaveOrder(ValidOrder())); Assert.Equal(0,_store.Saves); }
    [Fact] public void ValidOrderSaved() { Assert.Equal(99,Manager.SaveOrder(ValidOrder())); Assert.Equal(1,_store.Saves); Assert.Equal(100.5m,_store.LastOrder!.Lines[0].Total); }
    [Fact] public void NoSupplierRejected() { Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {SupplierId=0})); Assert.Equal(0,_store.Saves); }
    [Fact] public void EmptyOrderRejected() { Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Lines=[]})); Assert.Equal(0,_store.Saves); }
    [Fact] public void ZeroQuantityRejected() => Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Lines=[new(1,"Кава",0,10m)]}));
    [Fact] public void NegativePriceRejected() => Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Lines=[new(1,"Кава",1,-1m)]}));
    [Fact] public void ExcessPrecisionRejected() => Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Lines=[new(1,"Кава",1,1.001m)]}));
    [Fact] public void DuplicateProductRejected() => Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Lines=[new(1,"Кава",1,10m),new(1,"Кава",2,10m)]}));
    [Fact] public void NewDeliveredOrderRejected() => Assert.Throws<ArgumentException>(()=>Manager.SaveOrder(ValidOrder() with {Status="Delivered"}));
    [Fact] public void DeliveredOrderCannotBeEdited() { _store.Existing=ValidOrder() with {Id=7,Status="Delivered"}; Assert.Throws<InvalidOperationException>(()=>Manager.SaveOrder(ValidOrder() with {Id=7})); Assert.Equal(0,_store.Saves); }
    [Fact] public void ActiveOrderCanBeEdited() { _store.Existing=ValidOrder() with {Id=7}; Assert.Equal(7,Manager.SaveOrder(ValidOrder() with {Id=7,Status="Ordered"})); Assert.Equal("Ordered",_store.LastOrder!.Status); }
    [Fact] public void ActiveOrderCanBeCancelled() { _store.Existing=ValidOrder() with {Id=7,Status="Ordered"}; Assert.Equal(7,Manager.SaveOrder(ValidOrder() with {Id=7,Status="Cancelled"})); Assert.Equal("Cancelled",_store.LastOrder!.Status); }
    [Fact] public void MissingOrderCannotBeEdited() => Assert.Throws<InvalidOperationException>(()=>Manager.GetActiveOrder(7));
}
