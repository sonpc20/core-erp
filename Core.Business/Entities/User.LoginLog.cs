using Core.Attributes;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities
{
    public partial class User
    {
        [TableInfo("[Users.LoginLogs]")]
        public class LoginLog : LoginLog<LoginLog>
        {
            public class DataSource : QueryBase.ForCompany
            {
                [Where.GreaterOrEqual] public DateTime StartTime { set; get; }
                [Where.LesserOrEqual]  public DateTime EndTime   { set; get; }
                [Where.Equal]          public int      UserId    { set; get; }
            }
        }
        public class LoginLog<TLog> : MainDb.Entity<TLog>, ILoginLog where TLog : ModelBase, new()
        {
            #region Properties
            [FieldIdentity]                 public virtual int UserLoginLogId  { set; get; }
            [Field]                         public virtual int UserId          { set; get; }
            [Field("Tài khoản")]            public string      UserName        { set; get; }
            [Field]                         public int         CompanyId       { set; get; }
            [Field("Kết quả")]              public bool        Success         { set; get; }
            [Field]                         public string      PasswordEncrypt { set; get; }
            [Field("Mật khẩu")]             public string      Password        { set; get; }
            [Field("Thời gian đăng nhập")]  public DateTime    DateLogin       { set; get; }
            [Field("Ip đăng nhập")]         public string      Ip              { set; get; }
            #endregion                                                         
                                                                               
            [PropertyInfo("Stt")]           public int         Row             { set; get; }            
        }
        public interface ILoginLog
        {
            int      UserId          { set;      }
            string   UserName        { set;      }
            int      CompanyId       { set;      }
            bool     Success         { set; get; }
            DateTime DateLogin       { set;      }
            string   Ip              { set;      }
            string   Password        { set;      }
            string   PasswordEncrypt { set;      }
            void     Insert();
        }
    }
}
