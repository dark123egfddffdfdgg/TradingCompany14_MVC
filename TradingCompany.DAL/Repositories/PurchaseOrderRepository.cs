using Npgsql;
using NpgsqlTypes;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Interfaces;
namespace TradingCompany.DAL.Repositories;

// Ручна реалізація ADO.NET для таблиці purchase_orders.
public sealed class PurchaseOrderRepository : RepositoryBase, IPurchaseOrderRepository
{
    public PurchaseOrderRepository(NpgsqlConnection connection, NpgsqlTransaction? transaction = null)
        : base(connection, transaction) { }

    // CREATE: INSERT додає рядок, RETURNING повертає створений первинний ключ.
    public int Create(PurchaseOrder entity)
    {
        using var cmd = Command("INSERT INTO purchase_orders (supplier_id, order_date, status) VALUES (@supplier_id, @order_date, @status) RETURNING order_id");
        Bind(cmd, entity);
        entity.Id = (int)cmd.ExecuteScalar()!;
        return entity.Id;
    }

    // READ: отримуємо один рядок за його первинним ключем.
    public PurchaseOrder? GetById(int id)
    {
        using var cmd = Command("SELECT order_id, supplier_id, order_date, status FROM purchase_orders WHERE order_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    // READ: вручну перебираємо рядки, повертаючи список об'єктів.
    public List<PurchaseOrder> GetAll()
    {
        using var cmd = Command("SELECT order_id, supplier_id, order_date, status FROM purchase_orders ORDER BY order_id");
        using var reader = cmd.ExecuteReader();
        var result = new List<PurchaseOrder>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    // UPDATE: змінюємо лише запис з переданим ID.
    public bool Update(PurchaseOrder entity)
    {
        using var cmd = Command("UPDATE purchase_orders SET supplier_id = @supplier_id, order_date = @order_date, status = @status WHERE order_id = @id");
        Bind(cmd, entity);
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = entity.Id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // DELETE: повертаємо true, якщо видалено один рядок.
    public bool Delete(int id)
    {
        using var cmd = Command("DELETE FROM purchase_orders WHERE order_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // Параметри відокремлюють значення від SQL та захищають від SQL-ін'єкцій.
    private static void Bind(NpgsqlCommand cmd, PurchaseOrder entity)
    {
        cmd.Parameters.Add("supplier_id", NpgsqlDbType.Integer).Value = entity.SupplierId;
        cmd.Parameters.Add("order_date", NpgsqlDbType.Date).Value = entity.OrderDate;
        cmd.Parameters.Add("status", NpgsqlDbType.Text).Value = entity.Status;
    }

    // Вручну перетворюємо рядок з NpgsqlDataReader на C# об'єкт.
    private static PurchaseOrder Read(NpgsqlDataReader reader)
    {
        return new PurchaseOrder
        {
            Id = reader.GetInt32(0),
            SupplierId = reader.GetInt32(1),
            OrderDate = reader.GetFieldValue<DateOnly>(2),
            Status = reader.GetString(3),
        };
    }
}
