using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Notifications
{
    [Js("/Web/Projects/Core/Notifications/ManageNotifycationByUser.js")]
    public partial class ManageNotifycationByUser : GridModuleBase<Notification.User.ItemByUser, Notification.User.ItemByUser.DataSource>
    {
        [SetData] public string KnownText   { set; get; } = "Đã biết".Translate();
        [SetData] public string UnknownText { set; get; } = "Chưa biết".Translate();

        [SetData] public string ReadText    { set; get; } = "Đã đọc".Translate();
        [SetData] public string UnreadText  { set; get; } = "Chưa đọc".Translate();

        protected override void OnCreateQuery(Notification.User.ItemByUser.DataSource query)
        {
            query.UserId      = PortalContext.CurrentUser.User.UserId;
            query.SessionType = PortalContext.Session.SessionType;
        }
    }
}