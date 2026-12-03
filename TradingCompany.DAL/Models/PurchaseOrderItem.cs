namespace TradingCompany.DAL.Models;

// Модель одного рядка таблиці purchase_order_items.
public class PurchaseOrderItem
{
    public int Id { get; set; } // Первинний ключ, створюється PostgreSQL.
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
