using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Interfaces;

// Контракт для комплексних складських операцій, незалежний від PostgreSQL.
public interface IWarehouseStore
{
    List<Product> SearchProducts(string text, string sortBy, bool descending);
    List<Supplier> GetSuppliers();
    List<OrderSummary> GetActiveOrders();
    OrderDraft? GetOrder(int id);
    int SaveOrder(OrderDraft order);
}
public interface IUserStore
{
    UserAccount? Find(string login);
}
