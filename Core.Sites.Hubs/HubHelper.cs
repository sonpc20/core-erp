using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using System.Linq;

namespace Core.Sites.Hubs
{
    public class HubHelper : IHubHelper
    {
        public void PushNotification(Notification.Data data) =>
            data.Users.GroupBy(u => u.CompanyId)
                 .ForEach(g => g.SGroupJoin(AppHub.Server.GetUsers(g.Key, data.Notification.SessionType),
                     u => u.UserId,
                     us => us.UserId, (u, gu) => gu.ForEach(gui => AppHub.ReceiveNotification(gui.ConnectionId, data.Notification))));
    }
}