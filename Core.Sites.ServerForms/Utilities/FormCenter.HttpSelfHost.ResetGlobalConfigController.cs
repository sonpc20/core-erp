using Core.Api.Drivers.Server.Entities;
using Core.Business.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter 
    {
        public class ResetGlobalConfigController : Controller<ResetGlocalConfig.Request, ResetGlocalConfig.Response>
        {
            protected override void FillResponse(ResetGlocalConfig.Request request, ResetGlocalConfig.Response response)
            {
                var config = GlobalConfig.Get();
                WebCenter.Inst.SetGlobalConfig(config);
                Center.ShowMessage("Đã cập nhật GlocalConfig xong");
            }
        }
    }
}