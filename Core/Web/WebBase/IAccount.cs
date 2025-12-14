namespace Core.Web.WebBase
{
    public interface IAccount : IAccountBase
    {
        IUserLogin UserLogin { get; }
        IUserLogin UserLogin1 { get; }
        IUserLogin UserLogin2 { get; }
        
        bool GetAccountSessionFromToken(string token);
        bool Relogin(string sessionId, string password);
        IUserLogin GetByKey(int userId);
        
        bool Login(string userName, string password, bool encryptPassword);
    }

    public interface IAccountBase
    {
        bool GetAccount(object key);
        string GetKey();
    }
}