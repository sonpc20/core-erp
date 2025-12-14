using Core.Api.Drivers.WebHub.Entities;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Hubs;
using Core.Utility;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.WebHub
{
    public class PushNotificationController : CoreApiController<PushNotification.Request, PushNotification.Response>
    {
        protected override void FillResponse(PushNotification.Request request, PushNotification.Response response) => Singleton<HubHelper>.Inst.PushNotification(request.Data.JsonToObject<Notification.Data>());
    }
}