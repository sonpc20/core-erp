using Core.Extensions;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System;
using System.Web.UI;

namespace Core.Sites.Apps.Web.Controls
{
    public partial class Content : UserControl, IAjax
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra quyền => Nếu có quyền thì load ko thì lượn về trang Login
            var checkPermission = PortalContext.CurrentPage.UrlData.MenuItem == null || !PortalContext.Session.HasPers(PortalContext.CurrentPage.UrlData.MenuItem.ListPers.ToArray());
            if (checkPermission)
            {
                PortalContext.Session.SignOut();
                Response.Redirect(UrlHelper.Login, true);
                return;
            }

            // Load module sau khi đã check phân quyền hết tất cả
            var module = CreateModule(string.Empty);
            if (module != null) plc.Controls.Add(module);
            SetStartVariable();
            ResponseMessage.Current.JavaScript = "$(function(){ Hub.app = new AppHub(); new UrlState().start(res); })";
        }

        public static void SetStartVariable()
        {
            // Khởi động UrlState => maintain trang khi chuyển link không load lại trang
            if (PortalContext.Session.IAccountInfo.NeedChangePassword)
            {
                ResponseMessage.Current.JavaScript = $"App.needChangePassword = {PortalContext.Session.IAccountInfo.NeedChangePassword.ToJson()}";
                ResponseMessage.Current.JavaScript = $"App.typeChangePassword = {PortalContext.Session.IAccountInfo.TypeChangePassword.ToJson()}";
                if (PortalContext.Session.IAccountInfo.TotalDaysNotChangePassword > 0) ResponseMessage.Current.JavaScript = $"App.totalDaysNotChangePassword = {PortalContext.Session.IAccountInfo.TotalDaysNotChangePassword.ToJson()}";
            }
            if (!PortalContext.Session.IAccountInfo.UserLogin.RuleAccept) ResponseMessage.Current.JavaScript = $"App.showRuleAccept = true";

            ResponseMessage.Current.JavaScript = $"App.sessionId = {PortalContext.UserEncryt.ToJson()}";
        }

        public void LoadModule()
        {
            if (PortalContext.CurrentPage.UrlData == null) return;
            CreateModule(PortalContext.CurrentPage.PathAndQuery.T2);
        }
        public PortalModule CreateModule(string query) => (PortalModule)AppSetting.License.CreateModule_App(query);
        public void LoadModuleByControl()              => AppSetting.License.LoadModuleByControl_App();
        public void LoadScriptByModule()               => AppSetting.License.LoadScriptByModule_App();
    }
}