using Core.Business.Entities;

namespace Core.Business
{
    public interface IHubHelper
    {
        void PushNotification(Notification.Data data);        
    }
}