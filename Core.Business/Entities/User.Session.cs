using Core.Attributes;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;

namespace Core.Business.Entities
{
    public partial class User
    {
        [TableInfo("[Users.Sessions]", Name = "Phiên người dùng")]
        public class UserSession : UserSession<UserSession>
        {            
            public class ConfigRuntime
            {
                [PropertyIndex(Index = 0)] public int    LanguageId { set; get; }
                [PropertyIndex(Index = 1)] public string Theme      { set; get; }
            }
        }
        public class UserSession<TUserSession> : MainDb.Entity<TUserSession>, IUserSession where TUserSession : ModelBase, IUserSession, new()
        {
            #region Properties
            [FieldKey] public virtual int UserId  { set; get; }
            [Field]    public string      Session { set; get; }
            #endregion
            public void SaveSession(int userId, UserSession.ConfigRuntime configRuntime) => new TUserSession { UserId = userId, Session = configRuntime.SerializeToString() }.Upsert();
            public UserSession.ConfigRuntime GetSession(int userId)
            {                
                var us = Get(userId);
                if (us == null) return new UserSession.ConfigRuntime();
                return us.Session.Deserialize<UserSession.ConfigRuntime>();
            }
            protected virtual TUserSession Get(int userId) => SelectFirst(u => u.UserId == userId);
        }

        public interface IUserSession
        {
            int    UserId  { set; get; }
            string Session { set; get; }
            void SaveSession(int userId, UserSession.ConfigRuntime configRuntime);
            UserSession.ConfigRuntime GetSession(int userId);
        }
    }
}