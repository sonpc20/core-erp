using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class ReloadPermisionsOfCompanyController : Controller<ReloadPermisionsOfCompany.Request, ReloadPermisionsOfCompany.Response>
        {
            protected override void FillResponse(ReloadPermisionsOfCompany.Request request, ReloadPermisionsOfCompany.Response response) => WebCenter.Inst.Companies.ReloadPermisionsOfCompany(request.CompanyId);
        }
    }
}
