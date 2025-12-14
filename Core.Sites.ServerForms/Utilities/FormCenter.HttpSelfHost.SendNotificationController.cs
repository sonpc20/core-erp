//using Core.Api.Drivers.Server.Entities;
//using Core.Sites.Libraries.Business;

//namespace Core.Sites.ServerForms.Utilities
//{
//    public partial class FormCenter
//    {
//        public class SendNotificationController : Controller<SendNotification.Request, SendNotification.Response>
//        {
//            protected override void FillResponse(SendNotification.Request request, SendNotification.Response response)
//            {
//                ////WebCenter.Inst.SendNotification(request.NotificationId);
//                Inst.ShowMessage("Đã gửi thông báo " + request.NotificationId);
//            }
//        }
//    }
//}