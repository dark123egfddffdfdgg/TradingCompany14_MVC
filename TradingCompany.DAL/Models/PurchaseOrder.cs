namespace TradingCompany.DAL.Models;

// Модель одного рядка таблиці purchase_orders.
public class PurchaseOrder
{
    public int Id { get; set; } // Первинний ключ, створюється PostgreSQL.
    public int SupplierId { get; set; }
    public DateOnly OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
