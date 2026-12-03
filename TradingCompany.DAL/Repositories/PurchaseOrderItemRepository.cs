using Npgsql;
using NpgsqlTypes;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Interfaces;
namespace TradingCompany.DAL.Repositories;

// Ручна реалізація ADO.NET для таблиці purchase_order_items.
public sealed class PurchaseOrderItemRepository : RepositoryBase, IPurchaseOrderItemRepository
{
    public PurchaseOrderItemRepository(NpgsqlConnection connection, NpgsqlTransaction? transaction = null)
        : base(connection, transaction) { }

    // CREATE: INSERT додає рядок, RETURNING повертає створений первинний ключ.
    public int Create(PurchaseOrderItem entity)
    {
        using var cmd = Command("INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price) VALUES (@order_id, @product_id, @quantity, @unit_price) RETURNING item_id");
        Bind(cmd, entity);
        entity.Id = (int)cmd.ExecuteScalar()!;
        return entity.Id;
    }

    // READ: отримуємо один рядок за його первинним ключем.
    public PurchaseOrderItem? GetById(int id)
    {
        using var cmd = Command("SELECT item_id, order_id, product_id, quantity, unit_price FROM purchase_order_items WHERE item_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    // READ: вручну перебираємо рядки, повертаючи список об'єктів.
    public List<PurchaseOrderItem> GetAll()
    {
        using var cmd = Command("SELECT item_id, order_id, product_id, quantity, unit_price FROM purchase_order_items ORDER BY item_id");
        using var reader = cmd.ExecuteReader();
        var result = new List<PurchaseOrderItem>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    // UPDATE: змінюємо лише запис з переданим ID.
    public bool Update(PurchaseOrderItem entity)
    {
        using var cmd = Command("UPDATE purchase_order_items SET order_id = @order_id, product_id = @product_id, quantity = @quantity, unit_price = @unit_price WHERE item_id = @id");
        Bind(cmd, entity);
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = entity.Id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // DELETE: повертаємо true, якщо видалено один рядок.
    public bool Delete(int id)
    {
        using var cmd = Command("DELETE FROM purchase_order_items WHERE item_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // Параметри відокремлюють значення від SQL та захищають від SQL-ін'єкцій.
    private static void Bind(NpgsqlCommand cmd, PurchaseOrderItem entity)
    {
        cmd.Parameters.Add("order_id", NpgsqlDbType.Integer).Value = entity.OrderId;
        cmd.Parameters.Add("product_id", NpgsqlDbType.Integer).Value = entity.ProductId;
        cmd.Parameters.Add("quantity", NpgsqlDbType.Integer).Value = entity.Quantity;
        cmd.Parameters.Add("unit_price", NpgsqlDbType.Numeric).Value = entity.UnitPrice;
    }

    // Вручну перетворюємо рядок з NpgsqlDataReader на C# об'єкт.
    private static PurchaseOrderItem Read(NpgsqlDataReader reader)
    {
        return new PurchaseOrderItem
        {
            Id = reader.GetInt32(0),
            OrderId = reader.GetInt32(1),
            ProductId = reader.GetInt32(2),
            Quantity = reader.GetInt32(3),
            UnitPrice = reader.GetDecimal(4),
        };
    }
}
