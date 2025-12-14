using Core.Business;
using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class LogoutController : ApiController<LogoutController.RequestInfo, LogoutController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            // new User.DeviceSession.Query { UserId = PortalContext.CurrentUser.User.UserId, SessionKey = PortalContext.Session.IAccountInfo.LoginByToken.SessionKey }.Delele();
            new User.DeviceSession.QueryByUser { UserId = PortalContext.CurrentUser.User.UserId }.Delele();
            Alert(response, Const.APP_2);
        }

        public class RequestInfo : RequestBase { }
        public class Response : ResponseBase { }
    }
}