namespace TradingCompany.DAL.Models;

// Модель одного рядка таблиці suppliers.
public class Supplier
{
    public int Id { get; set; } // Первинний ключ, створюється PostgreSQL.
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
