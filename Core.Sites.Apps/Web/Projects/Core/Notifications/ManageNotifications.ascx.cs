using Core.Business;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Notifications
{
    [ManageModulePers(Add = Per.P_41, Edit = Per.P_42, Delete = Per.P_43)]
    public partial class ManageNotifications : GridModule<Notification, Notification.DataSource>
    {
        public void LoadNotifications()
        {
            new Notification.User.Item.Query { UserId = PortalContext.CurrentUser.User.UserId, SessionType = PortalContext.Session.SessionType }.GetList().Set("Items");            
        }

        public void UpdateKnown()
        {
            var queryUpdate = new Notification.User.QueryUpdate { UserId = PortalContext.CurrentUser.User.UserId, SessionType = PortalContext.Session.SessionType };
            queryUpdate.Building += () => queryUpdate.On(w => w.AndEq(f => f.Known, false));
            queryUpdate.Set(f => f.Known, true).Set(f => f.DateKnown, Stw.DateNow).Exe();
        }

        public void UpdateViewed()
        {
            new Notification.User.QueryUpdate { UserId = PortalContext.CurrentUser.User.UserId, SessionType = PortalContext.Session.SessionType, NotificationId = this.Query<int>("id") }
            .Set(f => f.Known, true).Set(f => f.DateKnown, Stw.DateNow)
            .Set(f => f.Viewed, true).Set(f => f.DateViewed, Stw.DateNow)
            .Exe();
        }

        protected override void ValidateDelete(DataDelete<Notification> data)
        {
            if (data.Entity.ContentJson.IsNotNull()) throw new ErrorMessageException(Const.M12);
        }
    }
}