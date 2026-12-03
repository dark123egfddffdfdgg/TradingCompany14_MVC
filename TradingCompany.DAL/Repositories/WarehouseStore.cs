using Npgsql;
using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Repositories;

// Використовуємо існуючі репозиторії IW1; комплексне збереження — одна транзакція.
public sealed class WarehouseStore(string connectionString) : IWarehouseStore
{
    public List<Product> SearchProducts(string text, string sortBy, bool descending)
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        return new ProductRepository(connection).Search(text, sortBy, descending);
    }
    public List<Supplier> GetSuppliers()
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        return new SupplierRepository(connection).GetAll();
    }
    public List<OrderSummary> GetActiveOrders()
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        using var cmd = new NpgsqlCommand("""
            SELECT o.order_id,o.supplier_id,s.name,o.order_date,o.status,
                   COALESCE(SUM(i.quantity*i.unit_price),0) AS total
            FROM purchase_orders o JOIN suppliers s ON s.supplier_id=o.supplier_id
            LEFT JOIN purchase_order_items i ON i.order_id=o.order_id
            WHERE o.status IN ('Draft','Ordered')
            GROUP BY o.order_id,o.supplier_id,s.name,o.order_date,o.status
            ORDER BY o.order_date DESC,o.order_id DESC
            """, connection);
        using var r = cmd.ExecuteReader();
        var result = new List<OrderSummary>();
        while (r.Read()) result.Add(new(r.GetInt32(0),r.GetInt32(1),r.GetString(2),r.GetFieldValue<DateOnly>(3),r.GetString(4),r.GetDecimal(5)));
        return result;
    }
    public OrderDraft? GetOrder(int id)
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        using var tx = connection.BeginTransaction(System.Data.IsolationLevel.RepeatableRead);
        var order = new PurchaseOrderRepository(connection,tx).GetById(id);
        if (order is null) return null;
        using var cmd = new NpgsqlCommand("SELECT i.product_id,p.name,i.quantity,i.unit_price FROM purchase_order_items i JOIN products p ON p.product_id=i.product_id WHERE i.order_id=@id ORDER BY i.item_id",connection,tx);
        cmd.Parameters.AddWithValue("id",id);
        var lines = new List<OrderLine>();
        using (var r = cmd.ExecuteReader())
            while (r.Read()) lines.Add(new(r.GetInt32(0),r.GetString(1),r.GetInt32(2),r.GetDecimal(3)));
        tx.Commit();
        return new(order.Id,order.SupplierId,order.OrderDate,order.Status,lines);
    }
    public int SaveOrder(OrderDraft order)
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        using var tx = connection.BeginTransaction();
        var orders = new PurchaseOrderRepository(connection,tx);
        var items = new PurchaseOrderItemRepository(connection,tx);
        var entity = new PurchaseOrder { Id=order.Id, SupplierId=order.SupplierId, OrderDate=order.Date, Status=order.Status };
        if (order.Id == 0) orders.Create(entity);
        else
        {
            // Блокуємо рядок і повторно перевіряємо статус перед записом.
            using var check = new NpgsqlCommand("SELECT status FROM purchase_orders WHERE order_id=@id FOR UPDATE",connection,tx);
            check.Parameters.AddWithValue("id",order.Id);
            var status = check.ExecuteScalar() as string;
            if (status is not ("Draft" or "Ordered")) throw new InvalidOperationException("Замовлення вже не активне або не існує.");
            if (!orders.Update(entity)) throw new InvalidOperationException("Замовлення не знайдено.");
            using var clear = new NpgsqlCommand("DELETE FROM purchase_order_items WHERE order_id=@id",connection,tx);
            clear.Parameters.AddWithValue("id",order.Id);
            clear.ExecuteNonQuery();
        }
        // Якщо хоча б одна позиція не збережеться, Dispose транзакції відкотить усі зміни.
        foreach (var line in order.Lines)
            items.Create(new PurchaseOrderItem { OrderId=entity.Id, ProductId=line.ProductId, Quantity=line.Quantity, UnitPrice=line.UnitPrice });
        tx.Commit();
        return entity.Id;
    }
}
