using Core.Api.Drivers.Server;
using Core.Api.Drivers.Server.Entities;
using Core.Business.Entities;
using Core.Sites.Libraries.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Business
{
    public abstract partial class ApiToServer
    {
        public abstract void ReloadConfigByCompany(int companyId);
        //public abstract void ReloadConfigByAdmin(int companyId);
        public abstract void UpdateGlobalConfig(GlobalConfig config);
        public abstract void ReloadPermisionsOfCompany(int companyId);
        public abstract void ReloadUser(int companyId, int userId);
        public abstract void ReloadPermissionOfUser(int companyId, int userId);
        protected abstract void SendNotificationByPermissions(int companyId, List<int> userIds, bool coverAllPermission, List<int> permissions, string title, Notification.Json content, string typeofEmail, bool sendFirebase);        

        public void SendNotification(int companyId, string title, Action<INotifyHelper> action)
        {
            var notifyHelper = new NotifyHelper { }; action(notifyHelper);
            SendNotificationByPermissions(companyId, notifyHelper.UserIds, notifyHelper.CoverPers, notifyHelper.Pers, title, notifyHelper.Content, notifyHelper.TypeOfEmail, notifyHelper.SendFireBase);
        }

        public void SendNotification(string title, Action<INotifyHelper> action) => SendNotification(PortalContext.CurrentUser.CurrentCompanyId, title, action);

        public void SendNewLabel()
        {
            if (PortalContext.Label.New.Count == 0) return;
            var newItems = PortalContext.Label.New.Select(n => n.Value).ToList();
            SendNewLabel(newItems);
        }
        public abstract void SendNewLabel(List<Label.QueueItem> items);

        public class IIS : ApiToServer
        {
            public WebCenter WebCenter => PortalContext.WebCenter;

            public override void ReloadConfigByCompany(int companyId)              => WebCenter.Companies.ReloadConfigByCompany(companyId);
            //public override void ReloadConfigByAdmin(int companyId)                => WebCenter.Companies.ReloadConfigByAdmin(companyId);
            public override void UpdateGlobalConfig(GlobalConfig config)           => WebCenter.SetGlobalConfig(config);
            public override void SendNewLabel(List<Label.QueueItem> items)         => WebCenter.SendNewLabel(items);
            public override void ReloadUser(int companyId, int userId)             => WebCenter.Companies.ReloadUser(companyId, userId);
            public override void ReloadPermissionOfUser(int companyId, int userId) => WebCenter.Companies.ReloadPermissionOfUser(companyId, userId);
            public override void ReloadPermisionsOfCompany(int companyId)          => WebCenter.Companies.ReloadPermisionsOfCompany(companyId);
            protected override void SendNotificationByPermissions(int companyId, List<int> userIds, bool coverAllPermission, List<int> permissions, string title, Notification.Json content, string typeofEmail, bool sendFirebase) => WebCenter.Companies.SendNotification(companyId, title, n => n.UserIds(userIds).Pers(permissions).CoverPers(coverAllPermission).Content(content).TypeOfEmail(typeofEmail).SendFireBase(sendFirebase));
        }
        public class Server : ApiToServer
        {
            public ServerDriver ServerDriver => PortalContext.GlobalConfig.ServerDriver;

            public override void    ReloadConfigByCompany(int companyId)              => ServerDriver.ResetConfigByCompany(new ResetConfigByCompany.Request { CompanyId = companyId });
            //public override void    ReloadConfigByAdmin(int companyId)                => ServerDriver.ResetConfigByCore(new ResetConfigByCore.Request { CompanyId = companyId });
            public override void    UpdateGlobalConfig(GlobalConfig config)           => ServerDriver.ResetGlocalConfig(new ResetGlocalConfig.Request { });
            public override void    SendNewLabel(List<Label.QueueItem> items)         => ServerDriver.SendNewLabel(new SendNewLabel.Request { Items = items });
            public override void    ReloadUser(int companyId, int userId)             => ServerDriver.ReloadUser(new ReloadUser.Request { CompanyId = companyId, UserId = userId });
            public override void    ReloadPermissionOfUser(int companyId, int userId) => ServerDriver.ReloadPermissionOfUser(new ReloadPermissionOfUser.Request { CompanyId = companyId, UserId = userId });
            public override void    ReloadPermisionsOfCompany(int companyId)          => ServerDriver.ReloadPermisionsOfCompany(new ReloadPermisionsOfCompany.Request { CompanyId = companyId });
            protected override void SendNotificationByPermissions(int companyId, List<int> userIds, bool coverAllPermission, List<int> permissions, string title, Notification.Json content, string typeofEmail, bool sendFirebase) => ServerDriver.SendNotificationByPermissions(new SendNotificationByPermissions.Request { CompanyId = companyId, UserIds = userIds, SendFirebase = sendFirebase, CoverAllPermission = coverAllPermission, Permissions = permissions, Title = title, Content = content });
        }
    }
}