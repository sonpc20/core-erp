using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Web;
using Core.Web.WebBase;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    public interface ISiteSession
    {
        IMemberSession IAccountInfo { get; }
        bool           IsLoging     { get; }
        SessionType    SessionType  { get; }

        bool HasPers       (params int[] permissions);
        bool CompanyHasPers(params int[] permissions);

        bool Authen(string token);
        bool Authen(string userName, string password, bool encryptPassword);
        bool Authen(string sessionId, string password);

        IUserLogin GetByKey(int userId);
        void ExtendTimeCookie();
        void SignOut();

        void ThrowIfObjectIdNotValid<TEntity>(TEntity t) where TEntity : IModelBase;
        void SetDefaultObjectId<TEntity>(TEntity t);
        void SetObjectId<TEntity>(TEntity t);
    }
    public class SiteSession<TMemberSession> : AccountSession<TMemberSession>, ISiteSession where TMemberSession : class, IMemberSession, new()
    {
        public IMemberSession IAccountInfo => AccountInfo;

        public bool CompanyHasPers(params int[] permissions) => AccountInfo.PersOfCompany().Contains(permissions);
        public bool HasPers       (params int[] permissions) => AccountInfo.Pers().Contains(permissions);

        public virtual void SetDefaultObjectId<TEntity>(TEntity t) { }
        public virtual void SetObjectId<TEntity>(TEntity t) { }
        public virtual void ThrowIfObjectIdNotValid<TEntity>(TEntity t) where TEntity : IModelBase { }
    }
}