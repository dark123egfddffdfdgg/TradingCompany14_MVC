using Npgsql;
using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Models;
namespace TradingCompany.DAL.Repositories;

public sealed class UserStore(string connectionString) : IUserStore
{
    public UserAccount? Find(string login)
    {
        using var connection = DatabaseSettings.OpenConnection(connectionString);
        using var cmd = new NpgsqlCommand("SELECT u.user_id, u.login, r.name, u.password_salt, u.password_hash, u.iterations FROM app_users u JOIN app_roles r ON r.role_id=u.role_id WHERE u.login=@login AND u.is_enabled", connection);
        cmd.Parameters.AddWithValue("login", login);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? new UserAccount(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetFieldValue<byte[]>(3), reader.GetFieldValue<byte[]>(4), reader.GetInt32(5)) : null;
    }
}
