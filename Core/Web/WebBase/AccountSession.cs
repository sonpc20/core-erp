using Core.Extensions;
using Core.Utility;
using System;
using System.Web;
using System.Web.Security;
namespace Core.Web.WebBase
{
    public class AccountSession<TAccountSession> : AccountSessionBase<TAccountSession, AccountSession<TAccountSession>> where TAccountSession : class, IAccount, new()
    {
        public bool Authen(string userName, string password, bool encryptPassword)
        {
            var t = new TAccountSession();
            if (t.Login(userName, password, encryptPassword)) { Authen(t); return true; }
            return false;
        }
        public bool Authen(string token)
        {
            var t = new TAccountSession();
            // Lấy ra thông tin đăng nhập bằng Token
            if (!t.GetAccountSessionFromToken(token)) return false;            

            var oldSession = AccountInfo;

            // Trường hợp mà chưa đăng nhập mà lại thực hiện đăng nhập qua token thì sẽ vào thẳng bằng token
            if(oldSession == null) { Authen(t, true); return true; }

            // Trường hợp mà đã đăng nhập rồi. Đúng với UserId cũ
            // Thì coi như có token hay ko cũng ko quan trọng
            if (t.UserLogin.UserId == oldSession.UserLogin.UserId) return true;

            // Ngược lại ko cùng User thì authen bằng token
            Authen(t, true);
            return true;
        }
        public bool Authen(string sessionId, string password)
        {
            var t = new TAccountSession();
            if (!t.Relogin(sessionId, password)) return false;
            Authen(t, true);
            return true;
        }
        public IUserLogin GetByKey(int userId)
        {
            var t = new TAccountSession();
            return t.GetByKey(userId);
        }
    }
    public class AccountSessionBase<TAccountSession, TInst> : Singleton<TInst> where TAccountSession : class, IAccountBase, new() where TInst: new()
    {
        private string keySession = string.Empty;
        protected string KeySession
        {
            get
            {
                if (keySession.IsNull()) keySession = typeof(TAccountSession).FullName;
                return keySession;
            }
        }
        protected TAccountSession Info
        {
            get => Get();
            set => Set(value);
        }

        public virtual SessionType SessionType => SessionType.Unknown;

        private TAccountSession Get()
        {
            if (HttpContext.Current.Session != null) return HttpContext.Current.Session[KeySession] as TAccountSession;
            return HttpContext.Current.Items[KeySession] as TAccountSession;
        }
        private void Set(TAccountSession value)
        {
            if (HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session[KeySession] = value;
                return;
            }

            HttpContext.Current.Items[KeySession] = value;
        }

        public bool IsLoging => Refresh();
        private bool Refresh()
        {
            bool isLogin = Info != null;
            if (!isLogin)
            {
                var cookie = HttpContext.Current.Request.Cookies[KeySession];
                isLogin = cookie != null && !string.IsNullOrEmpty(cookie.Value);
                if (isLogin)
                {
                    var t = new TAccountSession();
                    if (isLogin = t.GetAccount(cookie.Value)) Authen(t, true);
                }
            }
            return isLogin;
        }
        public TAccountSession AccountInfo
        {
            get
            {
                if (Info == null) Refresh();
                return Info;
            }
        }
        public void SignOut()
        {
            var cookie = new HttpCookie(KeySession)
            {
                Value = string.Empty,
                Expires = Stw.DateNow.AddHours(-1)
            };
            FormsAuthentication.SetAuthCookie(cookie.Value, true);
            HttpContext.Current.Response.Cookies.Add(cookie);
            HttpContext.Current.Request.Cookies.Clear();
            Info = null;
        }
        public void ExtendTimeCookie()
        {
            if (IsLoging) ExtendTimeCookieHelper();
        }
        protected void ExtendTimeCookieHelper(double hours = 12)
        {
            var cookie = new HttpCookie(KeySession)
            {
                Value = Info.GetKey(),
                Expires = Stw.DateNow.AddHours(hours)
            };
            FormsAuthentication.SetAuthCookie(cookie.Value, true);
            HttpContext.Current.Response.Cookies.Set(cookie);
        }

        public void Authen(TAccountSession model, bool setTimeCookie = true)
        {
            Info = model;
            if (setTimeCookie) ExtendTimeCookieHelper();
        }
    }
    public class NotAuthenException : Exception 
    {
        public NotAuthenException() : base("Hết phiên làm việc") { }
    }
    public class EndException : Exception { }
}