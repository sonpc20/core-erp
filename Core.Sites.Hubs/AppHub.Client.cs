using Core.Business.Entities;

namespace Core.Sites.Hubs
{
    public partial class AppHub
    {
        public static void ReceiveNotification(string connectionId, Notification notification) => Instance.Clients.Client(connectionId).receiveNotification(notification);
        public static void Logout(string connectionId, string msg) => Instance.Clients.Client(connectionId).logout(msg);
        public static void ReceiveMessage(string connectionId, string msg) => Instance.Clients.Client(connectionId).receiveMessage(msg);
        public static void NotifyUserStateChange(string connectionId, UserState u, bool remove) => Instance.Clients.Client(connectionId).notifyUserStateChange(u, remove);        
    }
}