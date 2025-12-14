using Core.Business;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Settings;
using Core.Web;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Helpers
{
    public partial class NotificationHelper
    {
        public partial class DataSave
        {
            public List<Notification.User>        Users           {         set; get; }
            public List<Notification.UserCompany> UserIds         {         set; get; } // Danh sách người dùng cần thực hiện gửi
            public Notification                   NewNotification {         set; get; }
            public Notification                   OldNotification {         set; get; }

            protected GlobalConfig                GlobalConfig    { private set; get; }
            public DataSave() => GlobalConfig = AppSetting.Context.GlobalConfig;

            public void Save(IDataBaseService service, bool saveEntity = true)
            {
                if (saveEntity)
                    NewNotification.InService(service).Upsert();

                if (Users == null)   Users   = new List<Notification.User> { };
                if (UserIds == null) UserIds = new List<Notification.UserCompany> { };

                // Nếu thay đổi lại là thông báo gửi tới hệ thống nào
                if (OldNotification != null && OldNotification.SessionType != NewNotification.SessionType)
                {
                    Users.ForEach(u => u.InService(service).Delete());
                    Users = new List<Notification.User> { };
                }

                // Những người dùng mới cần được thông báo
                UserIds.FindNewItems(Users, uc => uc.UserId, u => u.UserId).ForEach(uc => new Notification.User
                {
                    UserId         = uc.UserId,
                    CompanyId      = uc.CompanyId,
                    NotificationId = NewNotification.NotificationId,
                    SessionType    = NewNotification.SessionType
                }.InService(service).Insert());

                // Nếu là cập nhật lại thông báo thì đánh dấu lại để người dùng đọc lại
                UserIds.Join(Users, uc => uc.UserId, u => u.UserId, (uc, u) => { u.DateKnown = u.DateViewed = null; u.Known = u.Viewed = false; return u; }).ForEach(u => u.InService(service).Update());

                // Xóa những người dùng không cần được thông báo nữa
                Users.FindNewItems(UserIds, u => u.UserId, uc => uc.UserId).ForEach(u => u.InService(service).Delete());

                switch (NewNotification.SessionType)
                {
                    // case SessionType.Account: FireBase.Db.New.InService(service).InsertFromNotifycations(NewNotification.NotificationId, GlobalConfig.AfterNotLoginMobileNotReceiveNotify); break;
                }
            }
            public void Save() => ShTransaction.Do<MainDb.Service>(service => Save(service));
        }
        public static Notification New(Notification.Notify notifyFor = Notification.Notify.Normal, Notification.NotifyType notifyType = Notification.NotifyType.Notify, SessionType sessionType = SessionType.Account) => new Notification
        {
            IsActive        = true,
            Content         = string.Empty,
            ContentJson     = string.Empty,
            CreatedByUserId = BackendSetting.UserIdAdmin,
            CreatedDate     = Stw.DateNow,
            NotifyFor       = notifyFor,
            // SendNotify = true,
            UpdatedByUserId = BackendSetting.UserIdAdmin,
            UpdatedDate     = Stw.DateNow,
            TypeNotify      = notifyType,
            SessionType     = sessionType
        };
        private static void Send(int companyId, List<int> userIds, Notification notification)
        {
            var dataSave = new DataSave
            {
                NewNotification = notification,
                UserIds         = userIds.Distinct().Where(uId => uId > 0).Select(userId => $"{userId}:{companyId}").Select<string, Notification.UserCompany>(s => s).ToList()
            };
            dataSave.Save();
        }
        public static void Send(int companyId, List<int> userIds, Action<Notification> formatNotification, Notification.Notify notifyFor = Notification.Notify.Normal, Notification.NotifyType notifyType = Notification.NotifyType.Notify, SessionType sessionType = SessionType.Account)
        {
            var notification = New(notifyFor, notifyType, sessionType);
            formatNotification(notification);
            Send(companyId, userIds, notification);
        }
    }

    public interface INotifyHelper
    {
        INotifyHelper UserIds      (params int[]        userIds);
        INotifyHelper UserIds      (params int?[]      userIds);
        INotifyHelper UserIds      (List<int>          userIds);

        INotifyHelper Pers         (params int[]       pers);
        INotifyHelper Pers         (List<int>          pers);

        INotifyHelper CoverPers    (bool               coverPers);
        INotifyHelper Module       (string             module);
        INotifyHelper Data         (string key, object data);
        INotifyHelper MenuModule   (string             menuModule);
        INotifyHelper Content      (Notification.Json  content);

        INotifyHelper Body         (string             body);
        INotifyHelper Email<TEmail>() where TEmail : Notification.EmailBuilder;
        INotifyHelper TypeOfEmail  (string typeofEmail);

        INotifyHelper SendFireBase (bool sendFireBase);
    }

    public class NotifyHelper : INotifyHelper
    {
        public List<int>         UserIds      { get; private set; } = new List<int> { };
        public List<int>         Pers         { get; private set; } = new List<int> { };
        public bool              CoverPers    { get; private set; }
        public Notification.Json Content      { get; private set; } = new Notification.Json { };
        public string            TypeOfEmail  { get; private set; }
        public bool              SendFireBase { get; private set; }

        INotifyHelper INotifyHelper.CoverPers    (bool              coverPers)        { CoverPers          = coverPers;                                       return this; }
        INotifyHelper INotifyHelper.Data         (string            key, object data) { Content.Data[key]  = data;                                            return this; }
        INotifyHelper INotifyHelper.Module       (string            module)           { Content.Module     = module;                                          return this; }
        INotifyHelper INotifyHelper.MenuModule   (string            menuModule)       { Content.MenuModule = menuModule;                                      return this; }
        INotifyHelper INotifyHelper.Content      (Notification.Json content)          { Content            = content;                                         return this; }
        INotifyHelper INotifyHelper.Body         (string            body)             { Content.Body       = body;                                            return this; }
        INotifyHelper INotifyHelper.Pers         (params int[]      pers)             { Pers.AddRange(pers);                                                  return this; }
        INotifyHelper INotifyHelper.Pers         (List<int>         pers)             { Pers.AddRange(pers);                                                  return this; }
        INotifyHelper INotifyHelper.UserIds      (params int[]      userIds)          { UserIds.AddRange(userIds);                                            return this; }
        INotifyHelper INotifyHelper.UserIds      (List<int>         userIds)          { UserIds.AddRange(userIds);                                            return this; }
        INotifyHelper INotifyHelper.UserIds      (params int?[]     userIds)          { UserIds.AddRange(userIds.Where(id => id > 0).Select(id => id.Value)); return this; }
        INotifyHelper INotifyHelper.Email<TEmail>()                                   { TypeOfEmail = typeof(TEmail).GetTypeNameWithAssembly();               return this; }
        INotifyHelper INotifyHelper.TypeOfEmail  (string typeofEmail)                 { TypeOfEmail = typeofEmail;                                            return this; }
        INotifyHelper INotifyHelper.SendFireBase (bool sendFireBase)                  { SendFireBase = sendFireBase;                                          return this; }
    }
}