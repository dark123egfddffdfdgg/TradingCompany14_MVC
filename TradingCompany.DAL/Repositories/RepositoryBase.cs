using Npgsql;
namespace TradingCompany.DAL.Repositories;

public abstract class RepositoryBase
{
    private readonly NpgsqlConnection _connection;
    private readonly NpgsqlTransaction? _transaction;

    protected RepositoryBase(NpgsqlConnection connection, NpgsqlTransaction? transaction)
    {
        _connection = connection;
        _transaction = transaction;
    }

    // Тест може передати транзакцію, щоб усі CRUD-запити можна було відкотити.
    protected NpgsqlCommand Command(string sql)
    {
        return new NpgsqlCommand(sql, _connection, _transaction);
    }
}
