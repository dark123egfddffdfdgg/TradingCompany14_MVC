using Npgsql;
namespace TradingCompany.DAL;

// Єдине місце для отримання рядка підключення. Пароль не зберігаємо в GitHub.
public static class DatabaseSettings
{
    public static NpgsqlConnection OpenConnection(string connectionString)
    {
        var connection = new NpgsqlConnection(connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    public static string GetConnectionString(string variable = "TRADINGCOMPANY_DB")
    {
        return Environment.GetEnvironmentVariable(variable)
            ?? throw new InvalidOperationException($"Встановіть змінну середовища {variable}.");
    }
}
