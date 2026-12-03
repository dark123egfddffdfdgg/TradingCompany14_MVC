using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Interfaces;

// Контракт CRUD для сутності Product.
public interface IProductRepository
{
    int Create(Product entity);
    Product? GetById(int id);
    List<Product> GetAll();
    bool Update(Product entity);
    bool Delete(int id);
    List<Product> Search(string text, string sortBy, bool descending);
}
