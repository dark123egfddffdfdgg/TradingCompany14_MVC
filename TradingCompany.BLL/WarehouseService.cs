using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Models;
namespace TradingCompany.BLL;

public interface IWarehouseService
{
    List<Product> SearchProducts(string text, string sortBy, bool descending);
    List<Supplier> GetSuppliers();
    List<OrderSummary> GetActiveOrders();
    OrderDraft GetActiveOrder(int id);
    int SaveOrder(OrderDraft order);
}
public sealed class WarehouseService(IWarehouseStore store, Session session) : IWarehouseService
{
    // Перевірка ролі на рівні бізнес-логіки, а не лише приховані кнопки.
    private void RequireManager()
    {
        if (session.Role != AuthService.ManagerRole) throw new UnauthorizedAccessException("Доступ дозволений лише менеджеру складу.");
    }
    public List<Product> SearchProducts(string text, string sortBy, bool descending)
    {
        RequireManager();
        if (sortBy is not ("id" or "name" or "price" or "stock")) throw new ArgumentException("Невідоме сортування.");
        return store.SearchProducts(text.Trim(),sortBy,descending);
    }
    public List<Supplier> GetSuppliers() { RequireManager(); return store.GetSuppliers(); }
    public List<OrderSummary> GetActiveOrders() { RequireManager(); return store.GetActiveOrders(); }
    public OrderDraft GetActiveOrder(int id)
    {
        RequireManager();
        var order = store.GetOrder(id);
        if (order is null || order.Status is not ("Draft" or "Ordered")) throw new InvalidOperationException("Активне замовлення не знайдено.");
        return order;
    }
    public static void ValidateLine(OrderLine line)
    {
        if (line.ProductId <= 0) throw new ArgumentException("Оберіть товар.");
        if (line.Quantity <= 0) throw new ArgumentException("Кількість має бути додатною.");
        if (line.UnitPrice < 0 || line.UnitPrice > 9999999999.99m || decimal.Round(line.UnitPrice,2) != line.UnitPrice)
            throw new ArgumentException("Ціна має бути невід'ємною, до 2 десяткових знаків і в межах NUMERIC(12,2).");
    }
    public int SaveOrder(OrderDraft order)
    {
        RequireManager();
        if (order.Id < 0 || order.SupplierId <= 0) throw new ArgumentException("Оберіть постачальника.");
        if (order.Date == default) throw new ArgumentException("Оберіть дату.");
        if (order.Status is not ("Draft" or "Ordered" or "Cancelled") || (order.Id == 0 && order.Status == "Cancelled")) throw new ArgumentException("Недопустимий статус.");
        if (order.Lines.Count == 0) throw new ArgumentException("Додайте хоча б один товар.");
        var ids = new HashSet<int>();
        foreach (var line in order.Lines)
        {
            ValidateLine(line);
            if (!ids.Add(line.ProductId)) throw new ArgumentException("Товар не може дублюватися в замовленні.");
        }
        if (order.Id > 0) GetActiveOrder(order.Id);
        return store.SaveOrder(order);
    }
}
