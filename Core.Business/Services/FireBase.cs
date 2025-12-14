using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Core.Business.Services
{
    public class FireBase
    {
        public string FCM_PART { set; get; }
        public string BASE_PART { set; get; }
        public string FCM_TOKEN { set; get; }
        public string SENDER_ID { set; get; }
        public string DEFAULT_TO { set; get; } = "";

        public string Send(IRequest request)
        {
            var tRequest = WebRequest.Create(FCM_PART);
            tRequest.Method = "post";
            tRequest.ContentType = "application/json";
            var notification = new NotificationObject()
            {
                to = string.IsNullOrEmpty(request.DeviceId) ? DEFAULT_TO : request.DeviceId,
                notification = new NotificationData()
                {
                    title = request.Title,
                    body = request.Body,
                    data = request.Data,
                    typeAction = (byte)request.TypeAction,
                    sound = request.Sound ? "Enabled" : "Disable"
                }
            };
            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(notification);
            var byteArray = Encoding.UTF8.GetBytes(json);
            tRequest.Headers.Add(string.Format("Authorization: key={0}", FCM_TOKEN));
            tRequest.Headers.Add(string.Format("Sender: id={0}", SENDER_ID));
            tRequest.ContentLength = byteArray.Length;
            using (var dataStream = tRequest.GetRequestStream())
            {
                dataStream.Write(byteArray, 0, byteArray.Length);
                using (var tResponse = tRequest.GetResponse())                
                    using (var dataStreamResponse = tResponse.GetResponseStream())                    
                        using (var tReader = new StreamReader(dataStreamResponse)) return tReader.ReadToEnd();                
            }
        }
        public interface IRequest
        {
            string Title { get; }
            string Body { get; }
            string DeviceId { get; }
            bool Sound { get; }
            string Data { get; }
            TypeAction TypeAction { get; }
        }
        public enum TypeAction
        {
            Unknown = 0,
            Link = 1,
            Logout = 2,

            OrderChangeStatus = 3,
            PartnerReceiveCommision = 4,
            BackWallet = 5
        }
        public class NotificationObject
        {
            public string to { get; set; }
            public NotificationData notification { get; set; }
        }
        public class NotificationData
        {
            public string title { get; set; }
            public string body { get; set; }
            public string sound { get; set; }
            public string data { get; set; }
            public byte typeAction { get; set; }
        }
    }
}