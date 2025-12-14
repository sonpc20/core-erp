using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Sites.Libraries.Business;
using Core.Sites.WebHubs.Utilities;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class UpdateInfoController : ApiController<UpdateInfoController.RequestInfo, UpdateInfoController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            var avataUrl = FileHelper.Upload(request.File);
            var user = new User { UserId = PortalContext.CurrentUser.User.UserId };
            user.Set(f => f.Avatar, avataUrl).Update();
            response.Url = avataUrl;
        }

        public class RequestInfo : RequestBase
        {
            public string File { get; set; }
        }
        public class Response : ResponseBase
        {            
            public string Url { get; set; }
        }
    }
}