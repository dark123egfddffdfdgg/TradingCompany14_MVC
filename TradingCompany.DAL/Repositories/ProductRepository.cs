using Npgsql;
using NpgsqlTypes;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Interfaces;
namespace TradingCompany.DAL.Repositories;

// Ручна реалізація ADO.NET для таблиці products.
public sealed class ProductRepository : RepositoryBase, IProductRepository
{
    public ProductRepository(NpgsqlConnection connection, NpgsqlTransaction? transaction = null)
        : base(connection, transaction) { }

    // CREATE: INSERT додає рядок, RETURNING повертає створений первинний ключ.
    public int Create(Product entity)
    {
        using var cmd = Command("INSERT INTO products (name, sku, unit_price, stock_quantity) VALUES (@name, @sku, @unit_price, @stock_quantity) RETURNING product_id");
        Bind(cmd, entity);
        entity.Id = (int)cmd.ExecuteScalar()!;
        return entity.Id;
    }

    // READ: отримуємо один рядок за його первинним ключем.
    public Product? GetById(int id)
    {
        using var cmd = Command("SELECT product_id, name, sku, unit_price, stock_quantity FROM products WHERE product_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    // READ: вручну перебираємо рядки, повертаючи список об'єктів.
    public List<Product> GetAll()
    {
        using var cmd = Command("SELECT product_id, name, sku, unit_price, stock_quantity FROM products ORDER BY product_id");
        using var reader = cmd.ExecuteReader();
        var result = new List<Product>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    // UPDATE: змінюємо лише запис з переданим ID.
    public bool Update(Product entity)
    {
        using var cmd = Command("UPDATE products SET name = @name, sku = @sku, unit_price = @unit_price, stock_quantity = @stock_quantity WHERE product_id = @id");
        Bind(cmd, entity);
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = entity.Id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // DELETE: повертаємо true, якщо видалено один рядок.
    public bool Delete(int id)
    {
        using var cmd = Command("DELETE FROM products WHERE product_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // Пошук за назвою або артикулом. Стовпець сортування лише з білого списку.
    public List<Product> Search(string text, string sortBy, bool descending)
    {
        string column = sortBy switch
        {
            "name" => "name", "price" => "unit_price", "stock" => "stock_quantity",
            _ => "product_id"
        };
        string direction = descending ? "DESC" : "ASC";
        string orderBy = column == "product_id" ? $"{column} {direction}" : $"{column} {direction}, product_id ASC";
        using var cmd = Command($"SELECT product_id, name, sku, unit_price, stock_quantity FROM products WHERE name ILIKE @pattern OR sku ILIKE @pattern ORDER BY {orderBy}");
        cmd.Parameters.Add("pattern", NpgsqlDbType.Text).Value = "%" + text + "%";
        using var reader = cmd.ExecuteReader();
        var result = new List<Product>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    // Параметри відокремлюють значення від SQL та захищають від SQL-ін'єкцій.
    private static void Bind(NpgsqlCommand cmd, Product entity)
    {
        cmd.Parameters.Add("name", NpgsqlDbType.Text).Value = entity.Name;
        cmd.Parameters.Add("sku", NpgsqlDbType.Text).Value = entity.Sku;
        cmd.Parameters.Add("unit_price", NpgsqlDbType.Numeric).Value = entity.UnitPrice;
        cmd.Parameters.Add("stock_quantity", NpgsqlDbType.Integer).Value = entity.StockQuantity;
    }

    // Вручну перетворюємо рядок з NpgsqlDataReader на C# об'єкт.
    private static Product Read(NpgsqlDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Sku = reader.GetString(2),
            UnitPrice = reader.GetDecimal(3),
            StockQuantity = reader.GetInt32(4),
        };
    }
}
