using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class ResetConfigByCompanyController : Controller<ResetConfigByCompany.Request, ResetConfigByCompany.Response>
        {
            protected override void FillResponse(ResetConfigByCompany.Request request, ResetConfigByCompany.Response response)
            {
                WebCenter.Inst.Companies.ReloadConfigByCompany(request.CompanyId);
                Center.ShowMessage("Đã cập nhật Company.Config.Item cho " + request.CompanyId);
            }
        }
    }
}