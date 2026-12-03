using System.Security.Cryptography;
using System.Text;
using TradingCompany.BLL;
using TradingCompany.DAL.Interfaces;
using TradingCompany.DAL.Models;
using Xunit;
namespace TradingCompany.BLL.Tests;

public class AuthServiceTests
{
    // Фальшиве сховище у пам'яті: без підключення до реальної БД.
    private sealed class FakeUsers : IUserStore
    {
        public UserAccount? Find(string login)
        {
            if(login is not ("manager" or "viewer")) return null;
            byte[] salt=Enumerable.Range(1,16).Select(x=>(byte)x).ToArray();
            byte[] hash=Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes("test-password"),salt,100000,HashAlgorithmName.SHA256,32);
            return new(1,login,login=="manager"?"WarehouseManager":"Viewer",salt,hash,100000);
        }
    }
    private readonly AuthService _service=new(new FakeUsers());
    [Fact] public void CorrectPassword_ReturnsManagerSession() => Assert.Equal("WarehouseManager",_service.Login("manager","test-password").Role);
    [Fact] public void CorrectViewerPassword_ReturnsViewerRole() => Assert.Equal("Viewer",_service.Login("viewer","test-password").Role);
    [Fact] public void IncorrectPassword_Throws() => Assert.Throws<UnauthorizedAccessException>(()=>_service.Login("manager","wrong"));
    [Fact] public void MissingUser_Throws() => Assert.Throws<UnauthorizedAccessException>(()=>_service.Login("missing","test-password"));
    [Fact] public void EmptyLogin_Throws() => Assert.Throws<ArgumentException>(()=>_service.Login("","test-password"));
    [Fact] public void EmptyPassword_Throws() => Assert.Throws<ArgumentException>(()=>_service.Login("manager",""));
}
