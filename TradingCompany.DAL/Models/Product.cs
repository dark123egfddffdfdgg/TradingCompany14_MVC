namespace TradingCompany.DAL.Models;

// Модель одного рядка таблиці products.
public class Product
{
    public int Id { get; set; } // Первинний ключ, створюється PostgreSQL.
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
}
