using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class SendNotificationByPermissionsController : Controller<SendNotificationByPermissions.Request, SendNotificationByPermissions.Response>
        {
            protected override void FillResponse(SendNotificationByPermissions.Request request, SendNotificationByPermissions.Response response)
            {
                WebCenter.Inst.Companies.SendNotification(request.CompanyId, request.Title, n => n.Content(request.Content)
                    .UserIds(request.UserIds)
                    .CoverPers(request.CoverAllPermission)
                    .Pers(request.Permissions)
                    .TypeOfEmail(request.TypeEmail)
                    .SendFireBase(request.SendFirebase));
            }
        }
    }
}