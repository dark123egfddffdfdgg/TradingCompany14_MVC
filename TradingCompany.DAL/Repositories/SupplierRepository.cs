using Npgsql;
using NpgsqlTypes;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Interfaces;
namespace TradingCompany.DAL.Repositories;

// Ручна реалізація ADO.NET для таблиці suppliers.
public sealed class SupplierRepository : RepositoryBase, ISupplierRepository
{
    public SupplierRepository(NpgsqlConnection connection, NpgsqlTransaction? transaction = null)
        : base(connection, transaction) { }

    // CREATE: INSERT додає рядок, RETURNING повертає створений первинний ключ.
    public int Create(Supplier entity)
    {
        using var cmd = Command("INSERT INTO suppliers (name, phone, email) VALUES (@name, @phone, @email) RETURNING supplier_id");
        Bind(cmd, entity);
        entity.Id = (int)cmd.ExecuteScalar()!;
        return entity.Id;
    }

    // READ: отримуємо один рядок за його первинним ключем.
    public Supplier? GetById(int id)
    {
        using var cmd = Command("SELECT supplier_id, name, phone, email FROM suppliers WHERE supplier_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    // READ: вручну перебираємо рядки, повертаючи список об'єктів.
    public List<Supplier> GetAll()
    {
        using var cmd = Command("SELECT supplier_id, name, phone, email FROM suppliers ORDER BY supplier_id");
        using var reader = cmd.ExecuteReader();
        var result = new List<Supplier>();
        while (reader.Read()) result.Add(Read(reader));
        return result;
    }

    // UPDATE: змінюємо лише запис з переданим ID.
    public bool Update(Supplier entity)
    {
        using var cmd = Command("UPDATE suppliers SET name = @name, phone = @phone, email = @email WHERE supplier_id = @id");
        Bind(cmd, entity);
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = entity.Id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // DELETE: повертаємо true, якщо видалено один рядок.
    public bool Delete(int id)
    {
        using var cmd = Command("DELETE FROM suppliers WHERE supplier_id = @id");
        cmd.Parameters.Add("id", NpgsqlDbType.Integer).Value = id;
        return cmd.ExecuteNonQuery() == 1;
    }

    // Параметри відокремлюють значення від SQL та захищають від SQL-ін'єкцій.
    private static void Bind(NpgsqlCommand cmd, Supplier entity)
    {
        cmd.Parameters.Add("name", NpgsqlDbType.Text).Value = entity.Name;
        cmd.Parameters.Add("phone", NpgsqlDbType.Text).Value = entity.Phone;
        cmd.Parameters.Add("email", NpgsqlDbType.Text).Value = entity.Email;
    }

    // Вручну перетворюємо рядок з NpgsqlDataReader на C# об'єкт.
    private static Supplier Read(NpgsqlDataReader reader)
    {
        return new Supplier
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Phone = reader.GetString(2),
            Email = reader.GetString(3),
        };
    }
}
