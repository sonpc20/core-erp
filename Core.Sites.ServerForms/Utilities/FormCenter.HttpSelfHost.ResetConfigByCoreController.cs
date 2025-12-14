//using Core.Api.Drivers.Server.Entities;
//using Core.Sites.Libraries.Business;

//namespace Core.Sites.ServerForms.Utilities
//{
//    public partial class FormCenter
//    {
//        public class ResetConfigByCoreController : Controller<ResetConfigByCore.Request, ResetConfigByCore.Response>
//        {
//            protected override void FillResponse(ResetConfigByCore.Request request, ResetConfigByCore.Response response)
//            {
//                WebCenter.Inst.Companies.ReloadConfigByAdmin(request.CompanyId);
//                Center.ShowMessage("Đã cập nhật CompanyConfig cho " + request.CompanyId);
//            }
//        }
//    }
//}