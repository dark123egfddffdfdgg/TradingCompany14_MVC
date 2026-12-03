using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Interfaces;

// Контракт CRUD для сутності Supplier.
public interface ISupplierRepository
{
    int Create(Supplier entity);
    Supplier? GetById(int id);
    List<Supplier> GetAll();
    bool Update(Supplier entity);
    bool Delete(int id);
}
