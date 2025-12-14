using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Web.Api;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.WebHubs.Controllers.App.Notify
{
    public class ListNotifyController : ApiController<ListNotifyController.RequestInfo, ListNotifyController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            var dataSource = new Notification.User.ItemByUser.DataSource
            {
                Start = (request.PageIndex - 1) * request.PageSize,
                Length = request.PageSize,
                Viewed= request.Viewed,
                UserId = PortalContext.CurrentUser.User.UserId,
                SessionType = PortalContext.Session.SessionType
            };
            response.Data = dataSource.GetList();
            response.Total = dataSource.Count();
            response.PageSize = request.PageSize;
        }

        public class RequestInfo : RequestBase
        {
            public int PageSize { get; set; } = 20;
            public int PageIndex { get; set; }
            public bool? Viewed{ get; set; }

        }
        public class Response : ResponseBase
        {
            public List<Notification.User.ItemByUser> Data { get; set; }
            public int PageSize { get; set; }
            public long Total { get; set; }
        }
    }
}