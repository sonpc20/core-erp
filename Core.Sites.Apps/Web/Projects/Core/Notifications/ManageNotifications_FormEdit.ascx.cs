using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Helpers;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web;
using Core.Web.WebBase;
using System.Collections.Generic;

namespace Core.Sites.Apps.Web.Projects.Core.Notifications
{
    [Js("/Web/Projects/Core/Notifications/ManageNotifications_FormEdit.js")]
    public partial class ManageNotifications_FormEdit : FormEdit<Notification, ManageNotifications_FormEdit.DataSave>
    {
        public class DataSave : DataSaveBase
        {
            public NotificationHelper.DataSave Data { set; get; }
        }

        protected override void OnBeforeSave(DataSave data)
        {
            if (data.Old != null && data.Old.ContentJson.IsNotNull()) throw new ErrorMessageException(Const.M11);

            data.Data         = new NotificationHelper.DataSave { };
            data.Data.Users   = data.Entity.NotificationId == 0 ? new List<Notification.User> { } : Notification.User.New.InService(data.Service).SelectToList(u => u.NotificationId == data.Entity.NotificationId);
            data.Data.UserIds = data.Entity.SessionType == SessionType.Account ? User.Db.New.InService(data.Service).GetIsAdminAndIsBoss() : new List<Notification.UserCompany> { };

            data.Data.NewNotification = data.Entity;
            data.Data.OldNotification = data.Old;
        }

        protected override void OnAfterSave(DataSave data)
        {
            data.Data.Save(data.Service, false);
        }
    }
}