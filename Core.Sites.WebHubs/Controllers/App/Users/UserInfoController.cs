using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class UserInfoController : ApiController<UserInfoController.RequestInfo, UserInfoController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            response.Info = new User.Employee { UserId = PortalContext.CurrentUser.User.UserId }.GetOneByKey();
            response.AmountNotify = new Notification.User.ItemByUser.DataSource
            {
                Viewed = false,
                UserId = PortalContext.CurrentUser.User.UserId,
                SessionType = PortalContext.Session.SessionType
            }.GetSummary().Total;
        }

        public class RequestInfo : RequestBase { }
        public class Response : ResponseBase
        {
            public User.Employee Info { get; set; }
            public int AmountNotify { get; set; }
        }
    }
}