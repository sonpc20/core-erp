using Core.Sites.Libraries.Business;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.App.Notiffy
{
    public class NotifyTestController : ApiController<NotifyTestController.RequestInfo, NotifyTestController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            PortalContext.ApiToServer.SendNotification(request.Title, helper =>
            {
                helper
                .Body(request.Body)
                .UserIds(request.UserId)
                .Module(request.ScreenCode)
                .Data("RequestFormId", request.Data)
                .Data("Screen", "stway://app/leave-request-detail/"+request.Data)
                .SendFireBase(true);
            });
        }

        public class RequestInfo : RequestBase
        {
            public string Title { get; set; }
            public string Body { get; set; }
            public int UserId{ get; set; }
            public string ScreenCode { get; set; }
            public string Data { get; set; }
        }
        public class Response : ResponseBase
        {
        }
    }
}