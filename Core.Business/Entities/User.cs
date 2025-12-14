using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business;
using Core.Business.Enums;
using Core.Business.Services;
using Core.Business.Services.Templates;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Utility;
using Core.Utility.Json;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace Core.Business.Entities
{
    [Table]
    [TableExcludeValidateDelete("[Users.LoginLogs]")]
    [TableExcludeValidateDelete("[UserConfigs]")]
    [TableExcludeValidateDelete("[UserPermissions]")]
    [TableExcludeValidateDelete("[Users.Sessions]")]
    [TableExcludeValidateDelete("[Users.DashboardTabs]")]
    [TableExcludeValidateDelete("[Users.Columns]")]
    [ColumnForeignKey("CreatedByUserId")]
    [ColumnForeignKey("UpdatedByUserId")]
    [ColumnForeignKey("UserId_Receiver")]
    [ColumnForeignKey("UserId_Sender")]
    [ColumnForeignKey("UserIdForDashBoard")]
    public partial class User : MainDb.Entity<User>, IModel<int>, ICompanyValidate, IEntityForLogShowName, IUserLogin, IVersion
    {
        #region Properties
        [FieldIdentity]                                                                                                                                 public int               UserId              { set; get; }
        [FieldSearch("Tài khoản"), ValidatorLength(Min = 3, Max = 30, Stt = 1), ValidatorNotMultipleWhiteSpace, ValidatorNotAllowSpecialCharacter]      public string            UserName            { set; get; }
        [FieldSearch("Mã nhân viên"), ValidatorRequire, ValidatorLength(Max = 100)]                                                                     public string            EmployeeCode        { set; get; }
        [Field]                                                                                                                                         public string            UserNameCount       { set; get; }

        [Field("Mật khẩu"), JsonIgnore, ValidatorLength(Min = 8, Max = 100), ValidatorNotMultipleWhiteSpace(Stt = 1), ValidatorStrongPassword(Stt = 2)] public virtual string    Password            { set; get; }
        [FieldDenyUpdate]                                                                                                                               public string            PasswordApi         { set; get; }

        [FieldSearch("Họ và tên"), ValidatorRequire, ValidatorLength(Max = 50)]                                                                         public         string    FullName            { set; get; }
        [FieldSearch("Email"), ValidatorRequire, ValidatorEmail, ValidatorLength(Max = 50)]                                                             public         string    Email               { set; get; }
        [FieldSearch("Điện thoại"), ValidatorRequire, ValidatorLength(Max = 50)]                                                                        public         string    Mobile              { set; get; }
        [Field("Công ty"), ValidatorDenyValue0]                                                                                                         public         int       CompanyId           { set; get; }
        [Field("Ngày tạo", LogWhenChange = false), JsonConverter(typeof(DateTimeNullConverter))]                                                        public         DateTime? CreatedDate         { set; get; }
        [Field("Người tạo", LogWhenChange = false)]                                                                                                     public         int       CreatedBy           { set; get; }
        [PropertyInfo("Người tạo")]                                                                                                                     public         string    CreatedByName       { set; get; }
        [Field("Khóa")]                                                                                                                                 public         bool      IsLock              { set; get; }
        [Field, JsonIgnore] public int LockedBy { set; get; }
        [Field("Quản trị", Description = "Nếu là quản trị sẽ mặc định có toàn bộ quyền của Công ty")]                                                   public         bool      IsAdmin             { set; get; }
        [Field("Avatar"), ValidatorLength(Max = 200)]                                                                                                   public         string    Avatar              { set; get; }
        [Field("Vai trò", Description = "Vai trò trong Công ty/doanh nghiệp", TypeRef = typeof(Role))]                                                  public         int       RoleId              { set; get; }
        [Field("Boss", Description = "Nếu là 'Boss' sẽ mặc định có quyền mới khi cập nhật")]                                                            public         bool      IsBoss              { set; get; }

        [FieldDenyUpdate("Mã thiết lập lại mật khẩu")]                                                                                                  public         string    ResetPasswordCode   { set; get; }
        [FieldDenyUpdate("Mã thiết lập lại mật khẩu")]                                                                                                  public         DateTime? ResetPasswordExpiry { set; get; }

        [Field("Tài khoản đăng nhập")]                                                                                                                  public         bool      IsUser              { set; get; }
        [Field("Giới tính"), ValidatorDenyValue0]                                                                                                       public         Gender    Gender              { set; get; }

        [PropertyInfo("Giới tính")]                                                                                                                     public         string    GenderName => GetNameOf(Gender);

        [FieldSearch("CCCD"), ValidatorLength(Max = 100)]                                                                                               public         string    Ccccd               { set; get; }
        [Field("Địa chỉ"), ValidatorLength(Max = 500)]                                                                                                  public         string    Address             { set; get; }
        [Field("Ngày sinh")]                                                                                                                            public         DateTime? Birthday            { set; get; }
        [Field("Ngày reset")]                                                                                                                           public         DateTime? ResetDate           { set; get; }
        [FieldDenyUpdate("Còn phép")]                                                                                                                   public         decimal   AnnualLeaves        { set; get; }
        [Field]                                                                                                                                         public         int       ParentAccountId     { set; get; }
        #endregion

        [JsonIgnore]                                                                                                                                    public         int       TotalLoginFail      { set; get; }

        #region Property left join
                                                                                                                                                        public         int       CompanyParentId     { set; get; }

        [PropertyInfo("Công ty")]                                                                                                                       public         string    CompanyName         { set; get; }
                                                                                                                                                        public         string    SubDomain           { set; get; }

        [PropertyInfo("Tài khoản")]
        public string UserName2
        {
            get
            {
                if (SubDomain.IsNull()) return UserName;
                return $"{UserName}@{SubDomain}";
            }
        }

        #endregion

        //public bool Login()
        //{
        //    var table = ExeStore(MainDbStore.sp_Users_Login);
        //    if (table.Rows.Count != 0) ParseFrom(table.Rows[0]);
        //    return table.Rows.Count != 0;
        //}
        //public bool Login2(string password, bool onlyUser)
        //{
        //    var table = ExeStore("sp_Users_Login_2");
        //    if (table.Rows.Count != 0) ParseFrom(table.Rows[0]);
        //    return table.Rows.Count != 0 && (onlyUser || Password == password);
        //}
        public class LoginFailException : Exception, IExceptionMessage
        {
            public int Remain { private set; get; }
            public object[] DataFormats { private set; get; }

            public LoginFailException(string msg, int remain) : base(msg)
            {
                Remain = remain;
                DataFormats = new object[] { remain };
            }
        }

        protected override DataTable ExeByKey() => ExeStore(MainDbStore.sp_Users_GetByKey);
        public void UpdateInfo() => ExeStoreNoneQuery(MainDbStore.sp_Users_UpdateInfo);

        public partial class Db
        {
            public Pair<int, Param> ModuleDelete(string keySearch, string table, string fields, int companyId, string join, string where) => ExeStoreNoneQueryWithOutput("sp_Modules_Delete", keySearch, table, fields, companyId, join, where, string.Empty);
            public Pair<int, Param> ModuleUpdate(string keySearch, string table, string fields, int companyId, string join, string where, string set) => ExeStoreNoneQueryWithOutput("sp_Modules_Update", keySearch, table, fields, companyId, join, where, set, string.Empty);

            public Pair<List<T>, Param> ModuleGetData<T>(string keySearch, string table, string fields, int companyId, bool isEntityAuthor, int start, int length, string fieldOrder, string dir, string alias, string join, string where, string extendFieldSelect) where T : new()
                => ExeStoreToListWithOutput<T>("sp_Modules_GetData", keySearch, table, fields, companyId, isEntityAuthor, start, length, fieldOrder, dir, alias, join, where, extendFieldSelect, string.Empty);

            public int ModuleGetDataCount(string keySearch, string table, string fields, int companyId, string join, string where)
                => SelectFirstValue<int>("sp_Modules_GetData_Count", keySearch, table, fields, string.Empty, companyId, join, where);

            public T ModuleGetDataSummary<T>(string keySearch, string table, string fields, string fieldsSum, int companyId, string join, string where) where T : new()
                => ExeStoreToFirst<T>("sp_Modules_GetData_Count", keySearch, table, fields, fieldsSum, companyId, join, where);

            public Pair<List<T>, Param> ModuleSummary<T>(int companyId, string where, string select, string table, string groupBy) where T : new()
                => ExeStoreToListWithOutput<T>("sp_Modules_Summary_2", companyId, where, select, table, groupBy, string.Empty);
        }

        public DataTable DoLogin(string userName, string domain) => ExeStore("sp_Users_Login_3", userName, domain);

        public int Key
        {
            get => UserId;
            set => UserId = value;
        }

        [JsonIgnore] public string Name => UserName;

        [PropertyInfo("Stt")] public int       Row                 { get; set; }
        [Field]               public int       Version             { set; get; }
        [Field]               public bool      FirstChangePassword { set; get; }
        [Field]               public DateTime? LastChangePassword  { set; get; }

                              public bool      RuleAccept => true;

        [JsonIgnore]          public int       PartnerId => 0;

        public void UpdateLoginSuccess(int userId) => ExeStoreNoneQuery("sp_Users_UpdateLoginSuccess", userId);
        public void UpdateLoginFail(int userId)    => ExeStoreNoneQuery("sp_Users_UpdateLoginFail", userId);

        [Table]
        public class ForServer : MainDb.Entity<ForServer>
        {
            #region Properties
            [FieldIdentity] public int    UserId    { set; get; }
            [Field]         public string UserName  { set; get; }
            [Field]         public string FullName  { set; get; }
            [Field]         public string Email     { set; get; }
            [Field]         public int    CompanyId { set; get; }
            [Field]         public bool   IsLock    { set; get; }
            [Field]         public int    LockedBy  { set; get; }
            [Field]         public bool   IsAdmin   { set; get; }
            [Field]         public bool   IsBoss    { set; get; }
            #endregion

            public string PermissionIds { set; get; }

            [Join(JoinType = JoinType.Left, Table = "UserPermissions", KeyJoin = "UserId", FieldSelect = "PermissionIds")]
            public class DataSource : Query<ForServer>.ForCompany { }
        }

        public class Query : QueryBase.ForCompany
        {
            [Where.In(Field = nameof(UserId))] public List<int> UserIds { set; get; }
        }
        public class QueryByDepartment : QueryBase.ForCompany
        {
            public int DepartmentId { set; get; }

            protected override bool Condition => DepartmentId > 0;

            protected override void OnBuilding()
            {
                Join<JobTitleUser>(f => f.UserId).KeyE(f => f.UserId).OnEqual(f => f.TopJobTitle, true).OnEqual(f => f.DepartmentId, DepartmentId);
            }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() { TableName = MainDbTable.Users; Name = "Nhân viên"; NeedValidateDelete = true; IconCss = "bi bi-person-lines-fill"; }
        }

        [Table]
        public class Employee : MainDb.Entity<Employee>
        {
            [FieldIdentity]             public int       UserId        { set; get; }
            [Field("Mã nhân viên")]     public string    EmployeeCode  { set; get; }
            [FieldSearch("Tài khoản")]  public string    UserName      { set; get; }
            [Field]                     public string    UserNameCount { set; get; }
                                                         
            [FieldSearch("Họ và tên")]  public string    FullName      { set; get; }
            [FieldSearch]               public string    Email         { set; get; }
            [Field("Điện thoại")]       public string    Mobile        { set; get; }
            [Field("Avatar")]           public string    Avatar        { set; get; }
            [Field("Vai trò")]          public int       RoleId        { set; get; }
            [Field("Boss")]             public bool      IsBoss        { set; get; }
            [Field("Giới tính")]        public Gender    Gender        { set; get; }
            [PropertyInfo("Giới tính")] public string    GenderName => GetNameOf(Gender);

            [Field("CCCD")]             public string    Ccccd         { set; get; }
            [Field("Địa chỉ")]          public string    Address       { set; get; }
            [Field("Ngày sinh")]        public DateTime? Birthday      { set; get; }
        }

        [Table]
        public class ForBirthday : MainDb.Entity<ForBirthday>, IForBirthday
        {
            [FieldIdentity] public int        UserId               { set; get; }
            [Field]         public int        CompanyId            { set; get; }
            [Field]         public string     Email                { set; get; }
            [Field]         public string     FullName             { set; get; }
            [Field]         public string     EmployeeCode         { set; get; }
            [Field]         public string     Mobile               { set; get; }

                            public string     CompanyNameOfPartner { set; get; }
                            public int        PartnerId            { set; get; }

                            public ObjectType ObjectType => ObjectType.Employee;
                            public string     Code       => EmployeeCode;

                            public string     Phone { get => Mobile; set => Mobile = value; }

            public class Query : Query<ForBirthday>.ForCompany
            {
                public DateTime? Birthday { set; get; }

                protected override void OnBuilding()
                {
                    Join<Company>().Get(f => f.Name, e => e.CompanyNameOfPartner);
                    Where($"DATEPART(MONTH, e.{nameof(Birthday)}) = {Birthday.Value.Month} AND DATEPART(DAY, e.{nameof(Birthday)}) = {Birthday.Value.Day}");
                }
            }
        }
    }

    public class UserLoginInfo
    {
        private static readonly string PasswordEncrypt = "Hub123HaHiHiHa123@!@!!!@@!#$92029102";

        [PropertyIndex(Index = 0)] public string UserName { set; get; }
        [PropertyIndex(Index = 1)] public string Password { set; get; }

        public string Encryt()
        {
            var encrypt1 = this.SerializeToString().Encryt();
            return Cryptography.EncryptDataByTripleDES(encrypt1, PasswordEncrypt);
        }
        public static UserLoginInfo Decrypt(string encrypt)
        {
            try
            {
                var decrypt1 = Cryptography.DecryptDataByTripleDES(encrypt, PasswordEncrypt);
                return decrypt1.Decrypt().Deserialize<UserLoginInfo>();
            }
            catch
            {
                return new UserLoginInfo { };
            }
        }
    }
    public class UserChangePassword : User, IUserChangePassword
    {
        [Field("Mật khẩu mới"), ValidatorLength(Min = 8, Max = 100), ValidatorNotMultipleWhiteSpace(Stt = 1), ValidatorStrongPassword(Stt = 2)] public override string Password { set; get; }
        [PropertyInfo("Mật khẩu hiện tại")] public string OldPassword { set; get; }
        [PropertyInfo("Xác nhận mật khẩu mới")] public string RePassword { set; get; }
    }
    public class UserResetPassword
    {
        [Field("Mật khẩu mới"), ValidatorLength(Min = 8, Max = 100), ValidatorNotMultipleWhiteSpace(Stt = 1), ValidatorStrongPassword(Stt = 2)] public string Password { set; get; }
        [PropertyInfo("Xác nhận mật khẩu mới")] public string RePassword { set; get; }
    }
    public interface IUserChangePassword
    {
        string OldPassword { set; get; }
        string RePassword { set; get; }
    }
    public static class IUserLoginExtension
    {
        private const int LimitLoginFail = 5;
        public static bool RequestLogin(this IUserLogin user, string password, bool onlyUser, string domain, string domainRoot, int companyFullPermission, bool loginMustACong, bool isPasswordApi)
        {
            var us = user.UserName.Split('@');

            // Nếu có cấu hình domain chung
            // Mà domain đang chạy đúng là domain chung thì khi đăng nhập bắt buộc phải có @
            if (((domainRoot.IsNotNull() && domain == domainRoot) || loginMustACong) && us.Length < 2) return false;

            DataTable table;
            if (us.Length == 2)
            {
                if (us[0] == "admin") return false;
                if (us[0] == "superadmin") us[0] = "admin";
                table = user.DoLogin(us[0], us[1]); //ExeStore("sp_Users_Login_3", us[0], us[1]);
            }
            else
            {
                var subdomain = Company.GetSubDomain(domain);
                if (subdomain.IsNotNull()) table = user.DoLogin(user.UserName, subdomain);
                else
                {
                    table = user.DoLogin(user.UserName, string.Empty);

                    // Nếu đăng nhập không có @ và không đúng Domain thì chỉ có tài khoản của app mới được
                    if (table.Rows.Count > 0)
                    {
                        if (table.Rows[0][nameof(Company.CompanyId)].To<int>() != companyFullPermission) return false;
                    }
                }
            }

            if (table.Rows.Count > 0) user.ParseFrom(table.Rows[0]);
            if (user.UserId > 0)
            {
                if (user.TotalLoginFail >= LimitLoginFail) throw new ErrorMessageException(Const.MS143, LimitLoginFail);
                if (!onlyUser && ((!isPasswordApi && password != user.Password) || (isPasswordApi && password != user.PasswordApi)))
                {
                    var remainLoginFail = LimitLoginFail - user.TotalLoginFail;
                    throw new User.LoginFailException(Const.MS144, remainLoginFail);
                }
            }
            return table.Rows.Count != 0 && (onlyUser || (!isPasswordApi && user.Password == password) || (isPasswordApi && user.PasswordApi == password));
        }
    }
    public class UserForLogin
    {
        [PropertyInfo(Name = "Tài khoản"), ValidatorRequire, ValidatorLength(Min = 3, Max = 30, Stt = 1), ValidatorNotMultipleWhiteSpace] public string RealUserName { set; get; }
        [PropertyInfo(Name = "Mật khẩu"), JsonIgnore, ValidatorLength(Min = 8, Max = 100), ValidatorNotMultipleWhiteSpace(Stt = 1)] public string RealPassword { set; get; }
    }
    public class UserForResetPassWord
    {
        [PropertyInfo(Name = "Tài khoản"), ValidatorRequire, ValidatorLength(Min = 3, Max = 30, Stt = 1), ValidatorNotMultipleWhiteSpace] public string RealUserName { set; get; }
    }

    public class LoginByToken
    {
        [PropertyIndex(Index = 0)] public int UserId { set; get; }
        [PropertyIndex(Index = 1)] public DateTime? Date { set; get; }
        [PropertyIndex(Index = 2)] public Device Device { set; get; }
        [PropertyIndex(Index = 3)] public string SessionKey { set; get; }
        [PropertyIndex(Index = 4)] public int SecondsExpire { set; get; }

        private static readonly string PasswordEncrypt = "Hub123Zalo!@#!!!@@";
        public string Encryt()
        {
            var encrypt1 = this.SerializeToString().Encryt();
            return HttpUtility.UrlEncode(Cryptography.EncryptDataByTripleDES(encrypt1, PasswordEncrypt));
        }
        public static LoginByToken Decrypt(string encrypt)
        {
            try
            {
                var decrypt1 = Cryptography.DecryptDataByTripleDES(HttpUtility.UrlDecode(encrypt), PasswordEncrypt);
                if (decrypt1.IsNull()) decrypt1 = Cryptography.DecryptDataByTripleDES(encrypt, PasswordEncrypt);
                return decrypt1.Decrypt().Deserialize<LoginByToken>();
            }
            catch
            {
                return new LoginByToken { };
            }
        }
        public static string GetToken(int userId, Device device, string sessionKey = "", DateTime? date = null, int secondsExpire = 0) => new LoginByToken { UserId = userId, Date = date, SessionKey = sessionKey, Device = device, SecondsExpire = secondsExpire }.Encryt();
    }
    public interface IForBirthday
    {
        int        PartnerId            { set; get; }
        int        CompanyId            { set; get; }
        string     CompanyNameOfPartner { set; get; }
        string     Email                { set; get; }
        string     Phone                { set; get; }

        string     FullName             {      get; }
        ObjectType ObjectType           {      get; }

        string     Code                 {      get; }
    }

    public class UserEmailPassword
    {
        [PropertyInfo("Họ và tên"), Template]           public string FullName { set; get; }
        [PropertyInfo("Tài khoản"), Template]           public string UserName { set; get; }
        [PropertyInfo("Mật khẩu"), Template]            public string Password { set; get; }
        [PropertyInfo("Đường dẫn đăng nhập"), Template] public string LoginUrl { set; get; }
    }

    public class BirthdayInfo : BirthdayInfoPerson
    {
        [PropertyInfo("Công ty"), Template] public string CompanyName { set; get; }
        [PropertyInfo("Mã khách hàng"), Template] public override string Code { set; get; }
    }

    public class BirthdayInfoPerson
    {
        [PropertyInfo("Họ và tên"), Template] public string FullName { set; get; }
        [PropertyInfo("Ngày sinh"), Template] public DateTime? Birthday { set; get; }
        [PropertyInfo("Mã nhân viên"), Template] public virtual string Code { set; get; }
    }
}