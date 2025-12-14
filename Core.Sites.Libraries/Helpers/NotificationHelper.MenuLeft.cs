using Core.Business.Entities;
using Core.Web;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Helpers
{
    public partial class NotificationHelper
    {
        public class MenuLeft
        {
            public static void Reload(int companyId, int userId, string module, SessionType sessionType = SessionType.Account) => Send(companyId, new List<int> { userId }, notification => notification.ContentJson = new Notification.Json { Module = module }, Notification.Notify.ReloadMenu, Notification.NotifyType.Notify, sessionType);
        }
    }
}