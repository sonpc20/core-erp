using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Modules.Demos
{
    [Module]
    [Js("/Web/Modules/Demos/DemoModule1.js")]
    // [Css("/Web/Modules/Demos/DemoModule1.css")]
    // [ModulePers("Demo", Per.P_10)]
    public partial class DemoModule1 : PortalModule
    {
        //protected override void OnInitData()
        //{
        //    if (HasPers(Per.P_10)) throw new Error("Bạn không có quyền vào module này");
        //}

        // [AjaxRequireHasPers(Per.P_100)]
        public void HelloWord()
        {
            if (HasPers(Per.P_100)) throw new Error("Bạn không có quyền thực hiện chức năng này");

            this.AlertActionOk("Xin chào");
        }
    }
}