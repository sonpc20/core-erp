using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Settings;
using Core.Sites.Libraries.Business.CompanyCenter;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables : Notification.IServerSetting
        {
            public int    RunSendNotification_Time       { set; get; }
            public bool   RunSendNotification_SendEmail  { set; get; }
            public string Run_ST_ERP_Domain_Web_Internal { set; get; }
        }

        public partial class Worker
        {
            public partial class Send
            {
                public class SendNotification : JobByCompany<Notification.Data>
                {
                    protected override int Time => Worker.Center.Setting.RunSendNotification_Time;

                    protected override List<Notification.Data> GetData()
                    {
                        var datas = Notification.ForSend.QueryNotPush.Get().Select(n => new Notification.Data { Notification = n }).ToList();
                        var users = new Notification.User.QueryNotPush { }.GetList();
                        datas.SGroupJoin(users, d => d.Notification.NotificationId, u => u.NotificationId, (d, us) => d.Users = us.ToList());
                        return datas;
                    }

                    protected override void Process(Notification.Data data, CompanySettingInWorker setting)
                    {
                        Worker.Center.SendNotification(data);                        
                        new Notification { NotificationId = data.Notification.NotificationId }.Set(f => f.SendNotify, true).Update();

                        // Thêm đoạn bắn sang bảng FireBase nữa
                        var nJson = data.Notification.ContentJson.JsonToObject<Notification.Json>();

                        // Các notify cần bắn từ bản tin Notification
                        var notifies = new List<NotifyBase> { };
                        if (Worker.Center.Setting.RunSendNotification_SendEmail && data.Notification.TypeEmail.IsNotNull()) notifies.Add(new NotifyEmail { });    // Gửi email?
                        if (data.Notification.SendFireBase)                                                                 notifies.Add(new NotifyFireBase { }); // Gửi fireBase?

                        data.Users.ForEach(u => notifies.ForEach(n => 
                        {
                            n.Notification = data.Notification;
                            n.Center       = Worker.Center;
                            n.Setting      = setting;
                            n.Json         = nJson;
                            n.For(u);
                        }));
                    }

                    public abstract class NotifyBase
                    {
                        public Notification.ForSend Notification { set; get; }
                        public WebCenter Center { set; get; }
                        public CompanySetting Setting { set; get; }
                        public Notification.Json Json { set; get; }

                        public virtual void For(Notification.User user) { }
                    }
                    public class NotifyEmail : NotifyBase
                    {
                        Email email = null;
                        Email GetEmail(Notification.User u)
                        {
                            if (email.IsNotNull()) { email.EmailId = 0; return email; }

                            var emailBuilder           = Notification.TypeEmail.CreateInstance<Notification.EmailBuilder>();
                            emailBuilder.ServerSetting = Center.Setting;

                            Center.Companies.OnUseCompany(u.CompanyId, settingOfCopmanyUser => emailBuilder.SetData(Json, settingOfCopmanyUser));

                            email = new Email
                            {
                                CompanyId       = u.CompanyId,
                                Subject         = emailBuilder.BuildSubject(),
                                Body            = emailBuilder.BuildContent(),
                                DateNeedSend    = Stw.DateNow,
                                CreatedDate     = Stw.DateNow,
                                CreatedByUserId = BackendSetting.UserIdAdmin
                            };
                            return email;
                        }

                        public override void For(Notification.User user)
                        {
                            if (user.Email.IsNull()) return;

                            var mail = GetEmail(user);
                            mail.ToEmail = user.Email;
                            mail.Insert();
                        }
                    }
                    public class NotifyFireBase : NotifyBase
                    {
                        FireBase fireBase = null;
                        FireBase GetFireBase(Notification.User u)
                        {
                            if (fireBase.IsNotNull()) { fireBase.FireBaseId = 0; return fireBase; }

                            fireBase = new FireBase
                            {
                                CompanyId       = u.CompanyId,
                                DateNeedSend    = Stw.DateNow,
                                CreatedDate     = Stw.DateNow,
                                CreatedByUserId = BackendSetting.UserIdAdmin,

                                Title           = Notification.Name,
                                Body            = Notification.ContentJson
                            };
                            return fireBase;
                        }

                        public override void For(Notification.User user)
                        {
                            if (user.TokenFireBase.IsNull()) return;

                            var fb = GetFireBase(user);
                            fb.TokenFireBase = user.TokenFireBase;
                            fb.Insert();
                        }
                    }
                }
            }
        }
    }
}