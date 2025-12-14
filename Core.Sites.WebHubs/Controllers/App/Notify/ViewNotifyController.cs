using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.App.Notify
{
    public class ViewNotifyController : ApiController<ViewNotifyController.RequestInfo, ViewNotifyController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            new Notification.User.QueryUpdate { UserId = PortalContext.CurrentUser.User.UserId, SessionType = PortalContext.Session.SessionType, NotificationId = request.NotificationId }
            .Set(f => f.Known, true).Set(f => f.DateKnown, Stw.DateNow)
            .Set(f => f.Viewed, true).Set(f => f.DateViewed, Stw.DateNow)
            .Exe();

            response.AmountNotify = new Notification.User.ItemByUser.DataSource
            {
                Viewed      = false,
                UserId      = PortalContext.CurrentUser.User.UserId,
                SessionType = PortalContext.Session.SessionType
            }.GetSummary().Total;
        }

        public class RequestInfo : RequestBase
        {
            public int NotificationId { get; set; }

        }
        public class Response : ResponseBase
        {
            public int AmountNotify { get; set; }
        }
    }
}