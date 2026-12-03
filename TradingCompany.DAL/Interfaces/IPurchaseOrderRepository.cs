using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Interfaces;

// Контракт CRUD для сутності PurchaseOrder.
public interface IPurchaseOrderRepository
{
    int Create(PurchaseOrder entity);
    PurchaseOrder? GetById(int id);
    List<PurchaseOrder> GetAll();
    bool Update(PurchaseOrder entity);
    bool Delete(int id);
}
