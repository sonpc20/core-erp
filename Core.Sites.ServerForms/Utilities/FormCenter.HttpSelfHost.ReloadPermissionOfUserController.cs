using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class ReloadPermissionOfUserController : Controller<ReloadPermissionOfUser.Request, ReloadPermissionOfUser.Response>
        {
            protected override void FillResponse(ReloadPermissionOfUser.Request request, ReloadPermissionOfUser.Response response) => WebCenter.Inst.Companies.ReloadPermissionOfUser(request.CompanyId, request.UserId);
        }
    }
}
