using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Settings;
using Core.Utility;
using Core.Web.Extensions;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Core.Sites.Libraries.Business
{
    public interface IMemberSession : IAccount
    {
        List<int> Pers();
        List<int> PersOfCompany();
        User.UserSession.ConfigRuntime Config  { get; }
        Company                        Company { get; }

        void Goto(int companyId, int userId);
        void UnGoto();
        void SaveSession();

        //SessionType     SessionType                { get; }
        bool            NeedChangePassword         { get; }
        ChangePassword? TypeChangePassword         { get; }
        int             TotalDaysNotChangePassword { get; }
        void Reset();

        LoginByToken    LoginByToken               { get; }
    }
    public enum ChangePassword : byte
    {
        FirstNeedChangePassword       = 0,
        DaysExceededNotChangePassword = 1
    }
    public static class IMemberSessionExtension
    {
        public static int CompanyId_1(this IMemberSession session) => session.UserLogin1.CompanyId;
        public static int CompanyId_2(this IMemberSession session) => session.UserLogin2 == null ? 0 : session.UserLogin2.CompanyId;

        public static int User_1(this IMemberSession session) => session.UserLogin1.UserId;
        public static int User_2(this IMemberSession session) => session.UserLogin2 == null ? 0 : session.UserLogin2.UserId;
    }
    public abstract class MemberSession<TIUserLogin, TIUserSession, TILoginLog> : IMemberSession
        where TIUserLogin : class, IUserLogin, new()
        where TIUserSession : User.IUserSession, new()
        where TILoginLog : User.ILoginLog, new()
    {
        #region Config
        private User.UserSession.ConfigRuntime config1 = null;
        protected User.UserSession.ConfigRuntime Config1
        {
            get
            {
                if (config1 == null && User1 != null)
                    config1 = Singleton<TIUserSession>.Inst.GetSession(User1.UserId);
                return config1;
            }
        }

        private User.UserSession.ConfigRuntime config2 = null;
        protected User.UserSession.ConfigRuntime Config2
        {
            get
            {
                if (config2 != null && User2 != null)
                    config2 = Singleton<TIUserSession>.Inst.GetSession(User2.UserId);
                return config2;
            }
        }

        public User.UserSession.ConfigRuntime Config => Config2 ?? Config1;
        #endregion

        #region Thông tin công ty
        private Company company1 = null;
        protected Company Company1 
        { 
            get
            {
                if (company1 == null && User1 != null)                
                    company1 = Company.Get(User1.CompanyId);
                return company1;
            }
        }

        private Company company2 = null;
        protected Company Company2
        {
            get
            {
                if (company2 == null && User2 != null)
                    company2 = Company.Get(User2.CompanyId);
                return company2;
            }
        }

        public Company Company => Company2 ?? Company1;
        #endregion

        #region Thông tin người dùng
        public TIUserLogin User1 { private set; get; } // Người dùng đăng nhập đầu tiên
        public TIUserLogin User2 { private set; get; } // Người dùng mà User1 muốn thay quyền
        public TIUserLogin User => User2 ?? User1;

        public Device Device1 { set; get; }
        public Device Device2 { set; get; }

        public IUserLogin UserLogin => User;
        public IUserLogin UserLogin1 => User1;
        public IUserLogin UserLogin2 => User2;
        #endregion
        //public abstract SessionType SessionType { get; }

        private static List<int> PermissionsEmpty { set; get; } = new List<int>() { 0 };

        // Đảm bảo trong một lần Request thì lại load lại quyền một lần
        // Tránh mỗi lần phân quyền xong lại bắt nhân viên đăng xuất rồi đăng nhập lại
        public List<int> Pers() => Context.Get("Permissions", () =>
        {
            if (NeedChangePassword) return PermissionsEmpty;
            var pers = GetPermissions();
            pers.Add(0);
            return pers;
        });
        protected abstract List<int> GetPermissions();

        public List<int> PersOfCompany() => Context.Get("PersOfCompany", () => 
        {
            var pers = GetPersOfCompany();
            pers.Add(0);
            return pers;
        });
        protected abstract List<int> GetPersOfCompany();

        protected abstract string Decrypt(string key);
        protected abstract string Encryt(string userIds);
        protected virtual bool LoginMustACong => false;
        public bool GetAccount(object key)
        {
            //var userIds = Decrypt(key.ToString()).SplitTo<int>().Distinct().ToList();
            //return GetAccountHelper(userIds);

            List<UserDevice> users = null;
            var decrypt = Decrypt(key.ToString());
            if (decrypt.IsNull()) users = new List<UserDevice> { };
            else users = decrypt.Split(',').Select(v => (UserDevice)v).ToList();
            return GetAccountHelper(users);
        }
        private bool GetAccountHelper(List<UserDevice> users) //(List<int> userIds)
        {
            if (users.Count > 0)
            {
                var u1 = new TIUserLogin { UserId = users[0].UserId };
                if (u1.UserId > 0 && u1.GetByKey())
                {
                    User1 = u1;                    
                    Device1 = users[0].Device;                    
                }
                if (users.Count > 1)
                {
                    var u2 = new TIUserLogin { UserId = users[1].UserId };
                    if (u2.UserId > 0 && u2.GetByKey())
                    {
                        User2 = u2;                        
                        Device2 = users[1].Device;                        
                    }
                }
            }
            var isLogin = User1 != null;
            return isLogin;
        }

        public LoginByToken LoginByToken { private set; get; }
        public bool GetAccountSessionFromToken(string token)
        {
            var infoOfToken = GetUserFromToken(token);
            var users = new List<UserDevice> { infoOfToken.T1 };
            var result = GetAccountHelper(users);

            if (result)
                LoginByToken = infoOfToken.T2;

            return result;
        }
        public bool Relogin(string sessionId, string password)
        {
            var userEncrypt = sessionId.Deserialize<PortalContext.Encryt>();
            if (!IsRightPassword(userEncrypt.UserId_1, password)) return false;
            var users = new List<UserDevice>
            {
                new UserDevice { UserId = userEncrypt.UserId_1 }
            };
            if (userEncrypt.UserId_2 != 0) users.Add(new UserDevice { UserId = userEncrypt.UserId_2 });
            return GetAccountHelper(users);
        }
        private bool IsRightPassword(int userId, string password)
        {
            if (AppSetting.PasswordSuper.Equals(password)) return true;
            var user = new TIUserLogin { UserId = userId }; user.GetByKey();
            return user.Password.Equals(password.EncryptPassword());
        }
        protected Pair<UserDevice, LoginByToken> GetUserFromToken(string token)
        {
            var userInfo = LoginByToken.Decrypt(token);

            var result = new Pair<UserDevice, LoginByToken>
            {
                T1 = userInfo.SecondsExpire == 0 || userInfo.Date == null || (Stw.DateNow - userInfo.Date.Value).TotalSeconds <= userInfo.SecondsExpire ? 
                    new UserDevice { UserId = userInfo.UserId, Device = userInfo.Device } : UserDevice.Empty,
                T2 = userInfo
            };

            return result;
        }
        public string GetKey()
        {
            var users = new List<UserDevice> { };
            if (User1 != null) users.Add(new UserDevice { UserId = User1.UserId, Device = Device1 });
            if (User2 != null) users.Add(new UserDevice { UserId = User2.UserId, Device = Device2 });
            return Encryt(users.JoinString(u => u));
        }

        public bool Login(LoginInfo info)
        {
            if (info.UserName == "admin") return false;
            if (info.UserName == "superadmin") info.UserName = "admin";
            User1 = new TIUserLogin { UserName = info.UserName };

            var onlyUser = AppSetting.PasswordSuper.Equals(info.Password);
            var passwordEncrypt = info.EncryptPassword ? info.Password.EncryptPassword() : info.Password;

            bool result = false;
            User.LoginFailException ule = null;
            try
            {
                result = User1.RequestLogin(passwordEncrypt, onlyUser, info.PortalContextDomain, AppSetting.Domain, BackendSetting.CompanyFullPermission, LoginMustACong, info.IsPasswordApi);
                if (result) Device1 = info.Device;
            }
            catch (User.LoginFailException ex)
            {
                ule = ex;
            }
            if (result)
            {
                // Cập nhật lại thời điểm đăng nhập thành công
                User.UpdateLoginSuccess(User1.UserId);
                info.OnOk?.Invoke(User);
            }

            // Nếu đăng nhập không thành công thì sẽ lưu lại đếm số lần đăng nhập không thành công
            else User.UpdateLoginFail(User1.UserId);

            // Lưu log của việc đăng nhập. kể cả thành công hay không thành công
            var log = new TILoginLog { UserId = User1.UserId, UserName = User1.UserName, CompanyId = User1.CompanyId, Success = result };

            if (!log.Success)
            {
                log.Password = info.Password;
                log.PasswordEncrypt = passwordEncrypt;
            }

            log.DateLogin = Stw.DateNow;
            log.Ip = info.IP;
            log.Insert();

            if (ule != null)
            {
                if (ule.Remain > 0) throw ule;
                throw new ErrorMessageException(Const.CORE_8);
            }

            if (result) ResetHelper();
            return result;
        }
        public bool Login(string userName, string password, bool encryptPassword) => Login(new LoginInfo
        {
            UserName            = userName,
            Password            = password,
            EncryptPassword     = encryptPassword,
            IP                  = HttpContext.Current.Request.GetVisitorIPAddress(),
            PortalContextDomain = PortalContext.Domain
        });
        public void Goto(int companyId, int userId)
        {
            var companyIdsInParent = Company.New.GetCompanyIdInParent(User1.CompanyId).ToList();
            if (User1.CompanyId == BackendSetting.CompanyFullPermission)
                companyIdsInParent.Add(companyId);

            // Nếu Công ty Goto đến không thuộc Công ty con của User1 (User đăng nhập)
            if (!companyIdsInParent.Any(id => id == companyId)) throw new ErrorMessageException(Const.CORE_9);
            if (this.User_2() == userId || (User1.UserId == userId && User2 == null)) throw new ErrorMessageException(Const.CORE_10);
            if (User1.UserId == userId && User2 != null) User2 = null;
            else
            {
                var u2 = new TIUserLogin { UserId = userId };
                if (!u2.GetByKey()) throw new ErrorMessageException(Const.CORE_11);
                if (u2.CompanyId != companyId) throw new ErrorMessageException(Const.CORE_12);
                User2 = u2;
            }
            ResetHelper();
        }
        public void UnGoto()
        {
            if (User2 == null) throw new ErrorMessageException(Const.CORE_13);
            User2 = null;
            ResetHelper();
        }
        public void SaveSession() => Singleton<TIUserSession>.Inst.SaveSession(User.UserId, Config);

        public bool            NeedChangePassword         { private set; get; }
        public ChangePassword? TypeChangePassword         { private set; get; }
        public int             TotalDaysNotChangePassword { private set; get; }

        private void ResetHelper()
        {
            NeedChangePassword = false;
            //TypeChangePassword = null;
            //if (!User.FirstChangePassword)
            //{
            //    NeedChangePassword = true;
            //    TypeChangePassword = ChangePassword.FirstNeedChangePassword;
            //}
            //else
            //{
            //    var config = new CacheCompanyConfig { CompanyId = User.CompanyId }.Get();
            //    if (User.LastChangePassword != null)
            //    {
            //        var totalDaysNotChangePassword = (Stw.DateNow - User.LastChangePassword.Value).TotalDays;
            //        NeedChangePassword = totalDaysNotChangePassword > config.Config.AfterDaysMustChangePassword;
            //        TotalDaysNotChangePassword = (int)totalDaysNotChangePassword;
            //        if (NeedChangePassword) TypeChangePassword = ChangePassword.DaysExceededNotChangePassword;
            //    }
            //}
        }
        public void Reset()
        {
            User1?.GetByKey();
            User2?.GetByKey();

            ResetHelper();
        }

        public IUserLogin GetByKey(int userId)
        {
            var user = new TIUserLogin { UserId = userId };
            user.GetByKey();
            return user;
        }
    }
    public class LoginInfo
    {
        public string             UserName            { set; get; }
        public string             Password            { set; get; }
        public bool               EncryptPassword     { set; get; }
        public string             PortalContextDomain { set; get; } // PortalContext.Domain
        public string             IP                  { set; get; } // HttpContext.Current.Request.GetVisitorIPAddress()
        public Device             Device              { set; get; }
        public Action<IUserLogin> OnOk                { set; get; }
        public bool               IsPasswordApi       { set; get; }
    }
}