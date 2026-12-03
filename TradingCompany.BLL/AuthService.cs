using System.Security.Cryptography;
using System.Text;
using TradingCompany.DAL.Interfaces;
namespace TradingCompany.BLL;

public record Session(int UserId, string Login, string Role);
public interface IAuthService { Session Login(string login, string password); }
public sealed class AuthService(IUserStore users) : IAuthService
{
    public const string ManagerRole = "WarehouseManager";
    public Session Login(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password)) throw new ArgumentException("Введіть логін та пароль.");
        if (login.Length > 100 || password.Length > 256) throw new ArgumentException("Завеликий логін або пароль.");
        var account = users.Find(login.Trim());
        if (account is null) throw new UnauthorizedAccessException("Невірний логін або пароль.");
        // PBKDF2 із випадковою сіллю; порівняння без раннього завершення.
        var hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), account.Salt, account.Iterations, HashAlgorithmName.SHA256, 32);
        if (!CryptographicOperations.FixedTimeEquals(hash, account.Hash)) throw new UnauthorizedAccessException("Невірний логін або пароль.");
        return new(account.Id,account.Login,account.Role);
    }
}
