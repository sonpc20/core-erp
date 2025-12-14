using Core.Web.Api;

namespace Core.Api.Drivers.WebHub.Entities
{
    public class PushNotification
    {
        public class Request
        {
            public string Data { set; get; } // public Notification.Data Data { set; get; }
        }

        public class Response : ResponseBase
        {

        }
    }
}