using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class ReloadUserController : Controller<ReloadUser.Request, ReloadUser.Response>
        {
            protected override void FillResponse(ReloadUser.Request request, ReloadUser.Response response) => WebCenter.Inst.Companies.ReloadUser(request.CompanyId, request.UserId);
        }
    }
}