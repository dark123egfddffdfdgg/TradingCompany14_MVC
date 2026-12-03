namespace TradingCompany.DAL.Models;

// Обліковий запис з хешем, а не відкритим паролем.
public record UserAccount(int Id, string Login, string Role, byte[] Salt, byte[] Hash, int Iterations);
public record OrderSummary(int Id, int SupplierId, string Supplier, DateOnly Date, string Status, decimal Total);
public record OrderLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}
public record OrderDraft(int Id, int SupplierId, DateOnly Date, string Status, IReadOnlyList<OrderLine> Lines);
