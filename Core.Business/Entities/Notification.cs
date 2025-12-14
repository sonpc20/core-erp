using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Settings;
using Core.Web;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    [Table]
    [TableExcludeValidateDelete("[Notifications.Users]")]
    public class Notification : MainDb.EntityAuthor<Notification>, IModel<int>, IVersion
    {
        #region Properties
        [FieldIdentity]                      public int              NotificationId { set; get; }
        [Field("Tiêu đề"), ValidatorRequire] public string           Name           { set; get; }
        [Field("Nội dung")]                  public string           Content        { set; get; }
        [Field("Kích hoạt")]                 public bool             IsActive       { set; get; }
        [Field("Loại bảnh báo")]             public NotifyType       TypeNotify     { set; get; }
        [Field]                              public Notify           NotifyFor      { set; get; }
        [Field("Bắt buộc xem")]              public bool             MustView       { set; get; }
                                             
        [Field]                              public string           ContentJson    { set; get; }
        [Field]                              public int              ObjectId       { set; get; }
        [Field]                              public ObjectType       ObjectType     { set; get; }
        [Field("Hệ thống")]                  public SessionType      SessionType    { set; get; }
        [Field]                              public bool             SendNotify     { set; get; }
        [Field("Kích thước")]                public NotifyDialogSize DialogSize     { set; get; }
        [Field]                              public string           TypeEmail      { set; get; }
        [Field]                              public bool             SendFireBase   { set; get; }
        
        public int Key
        {
            get => NotificationId;
            set => NotificationId = value;
        }

        [Field] public int Version { set; get; }
        #endregion

        public class DataSource : QueryBase
        {
            [Where.LesserOrEqual (Field = nameof(CreatedDate))] public DateTime? FromDate  {         set; get; }
            [Where.GreaterOrEqual(Field = nameof(CreatedDate))] public DateTime? ToDate    {         set; get; }
            [Where.Equal         (AllowDefault = true)]         public Notify    NotifyFor { private set; get; }

            protected override void OnBuilding()
            {
                On(w => w.AndAlso(b => b.AndNull(e => e.ContentJson).OrEq(e => e.ContentJson, string.Empty)));
            }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Notifications]") { Name = "Thông báo"; IconCss = "bi bi-bell"; NeedValidateDelete = true; }
        }

        [TableInfo("[Notifications.Users]")]
        public class User : MainDb.Entity<User>
        {
            #region Properties
            [FieldIdentity] public int         NotificationUserId { set; get; }
            [Field]         public int         NotificationId     { set; get; }
            [Field]         public int         CompanyId          { set; get; }
            [Field]         public int         UserId             { set; get; }
            [Field]         public bool        Viewed             { set; get; }
            [Field]         public DateTime?   DateViewed         { set; get; }
            [Field]         public bool        Known              { set; get; }
            [Field]         public DateTime?   DateKnown          { set; get; }
            [Field]         public SessionType SessionType        { set; get; }
                            public string      Email              { set; get; }
                            public string      TokenFireBase      { set; get; }
            #endregion      

            [PropertyInfo("Stt")]                    public int         Row                { get; set; }

            public class QueryUpdate : QueryBase
            {
                [Where.Equal(AllowDefault = true)] public int         UserId         { set; get; }
                [Where.Equal(AllowDefault = true)] public SessionType SessionType    { set; get; }
                [Where.Equal]                      public int         NotificationId { set; get; }
            }

            public class QueryNotPush : QueryBase
            {
                [Where.Equal(Alias = "n")] public bool IsActive   { private set; get; } = true;
                [Where.Equal(Alias = "n")] public bool SendNotify { private set; get; } = false;

                protected override void OnBuilding()
                {
                    Join<Notification>("n");
                    Join<User>().Get(f => f.Email);
                    JoinLeft<Entities.User.DeviceSession>(f => f.UserId).KeyE(f => f.UserId).Get(f => f.TokenFireBase);
                }
            }

            public class Item
            {
                                                                                         public int              NotificationId { set; get; }
                [PropertyInfo("Tiêu đề")]                                                public string           Name           { set; get; }
                [PropertyInfo("Nội dung")]                                               public string           Content        { set; get; }
                [PropertyInfo("Ngày cập nhật")]                                          public DateTime         UpdatedDate    { set; get; }
                [PropertyInfo("Đã đọc", Description = "Thông báo đã được đọc hay chưa")] public bool             Known          { set; get; }
                [PropertyInfo("Đã xem", Description = "Đã biết là có thông báo này")]    public bool             Viewed         { set; get; }
                                                                                         public NotifyType       TypeNotify     { set; get; }
                                                                                         public bool             MustView       { set; get; }
                [PropertyInfo("Stt")]                                                    public int              Row            { get; set; }
                                                                                         public string           ContentJson    { set; get; }
                                                                                         public NotifyDialogSize DialogSize     { set; get; }

                public class Query : Notification.QueryBase
                {
                    [Where.Equal(AllowDefault = true)] public Notify      NotifyFor   { private set; get; }
                    [Where.Equal(AllowDefault = true)] public SessionType SessionType {         set; get; }
                    [Where.Equal(Alias = "u")]         public int         UserId      {         set; get; }

                    protected override void OnBeforeBuilding()
                    {
                        FieldOrder = $"{nameof(UpdatedDate)} {Const.DESC}, u.{nameof(Known)}";
                        Dir        = Const.ASC;
                    }

                    protected override void OnBuilding()
                    {
                        Join<User>("u", f => f.NotificationId).KeyE(f => f.NotificationId).Gets(f => f.Known, f => f.Viewed);
                    }
                }
            }

            [Table]
            public class ItemByUser : MainDb.Entity<ItemByUser>
            {
                [Field]                                                                   public int              NotificationId { set; get; }
                [Field("Tiêu đề")]                                                        public string           Name           { set; get; }
                [Field("Nội dung")]                                                       public string           Content        { set; get; }
                [Field("Ngày sửa")]                                                       public DateTime         UpdatedDate    { set; get; }
                                                                                          
                [Field]                                                                   public NotifyType       TypeNotify     { set; get; }
                [Field]                                                                   public bool             MustView       { set; get; }
                                                                                          
                [Field]                                                                   public string           ContentJson    { set; get; }
                [Field]                                                                   public NotifyDialogSize DialogSize     { set; get; }
                [Field("Ngày tạo")]                                                       public DateTime?        CreatedDate    { set; get; }
                                                                                          
                [PropertyInfo("Stt")]                                                     public int              Row            { get; set; }
                [PropertyInfo("Đã biết", Description = "Thông báo đã được đọc hay chưa")] public bool             Known          { set; get; }
                [PropertyInfo("Đã đọc", Description = "Đã biết là có thông báo này")]     public bool             Viewed         { set; get; }

                public class DataSource : Query<ItemByUser>
                {
                    [Where.Equal(AllowDefault = true)]               public Notify      NotifyFor   { private set; get; } = Notify.Normal;
                    [Where.Equal(AllowDefault = true)]               public SessionType SessionType {         set; get; }
                    [Where.Equal(Alias = "nu", AllowDefault = true)] public int         UserId      {         set; get; }
                    [Where.Equal(Alias = "nu")]                      public bool?       Viewed      {         set; get; }

                    protected override void OnBuilding()
                    {
                        Join<User>("nu", f => f.NotificationId).KeyE(f => f.NotificationId).Gets(f => f.Known, f => f.Viewed);
                    }
                }
            }
        }
        public enum NotifyType : byte
        {
            [FieldInfo("Thông báo")]       Notify  = 0,
            [FieldInfo(Name = "Cảnh báo")] Warning = 1,
            [FieldInfo("Tin tức")]         News    = 2
        }
        public enum Notify
        {
            Normal     = 0,
            ReloadMenu = 1
        }
        public class Json
        {   
            public string                     Module     { set; get; }
            public string                     Body       { set; get; }
            public Dictionary<string, object> Data       { set; get; } = new Dictionary<string, object> { }; 
            public string                     MenuModule { set; get; } // Đánh dấu là module này có sự thay đổi về menu trái            

            public static implicit operator string(Json jsonContent) => jsonContent.ToJson2();
        }

        public class UserCompany
        {
            public int UserId    { set; get; }
            public int CompanyId { set; get; }

            public static implicit operator UserCompany(string value)
            {
                if (value.IsNull()) return new UserCompany { };
                var ss = value.Split(':');
                return new UserCompany { UserId = Convert.ToInt32(ss[0]), CompanyId = Convert.ToInt32(ss[1]) };
            }
        }
        
        public class ForSend : Notification, ICompanyValidate
        {
            public int CompanyId { set; get; } = BackendSetting.CompanyFullPermission;

            public class QueryNotPush : QueryBase
            {
                [Where.Equal(Alias = "n")] public bool IsActive   { private set; get; } = true;
                [Where.Equal(Alias = "n")] public bool SendNotify { private set; get; } = false;

                public static List<ForSend> Get() => new QueryNotPush { }.Cast<ForSend>().ToList();
            }
        }
        public class Data : ICompanyValidate
        {
            public ForSend Notification { set; get; }
            public List<User> Users { set; get; }
            public int CompanyId
            {
                set => Notification.CompanyId = value;
                get => Notification.CompanyId;
            }
        }
        public enum NotifyDialogSize : byte
        {
            [FieldInfo(Name = "Nhỏ")]           Normal     = 0,
            [FieldInfo(Name = "Lớn")]           Lg         = 1,
            [FieldInfo(Name = "Siêu lớn")]      LgSuper    = 2,
            [FieldInfo(Name = "Toàn màn hình")] Fullscreen = 3
        }

        public interface IServerSetting
        {
            string Run_ST_ERP_Domain_Web_Internal { get; }
        }

        public abstract class EmailBuilder
        {
            public IServerSetting             ServerSetting  { set; get;         }
            public Dictionary<string, object> Values         { get; private set; }
            public CompanySetting             CompanySetting { get; private set; }

            public void SetData(Json json, CompanySetting setting)
            {
                CompanySetting = setting;
                Values         = json?.Data;
                OnSetData(json);
            }
            protected virtual void OnSetData(string json) { }
            public abstract string BuildContent();
            public abstract string BuildSubject();
        }
    }
}