using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Interfaces;

// Контракт CRUD для сутності PurchaseOrderItem.
public interface IPurchaseOrderItemRepository
{
    int Create(PurchaseOrderItem entity);
    PurchaseOrderItem? GetById(int id);
    List<PurchaseOrderItem> GetAll();
    bool Update(PurchaseOrderItem entity);
    bool Delete(int id);
}
