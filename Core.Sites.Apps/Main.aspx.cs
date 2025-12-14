using Core.Extensions;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Web.WebBase;
using System;
using System.Web.UI;

namespace Core.Sites.Apps
{
    public partial class Main : Page, IAjax
    {
        /// <summary>
        /// Trang Main luôn được kiểm tra trạng thái đăng nhập
        /// Nếu chưa đăng nhập sẽ chuyển tới trang đăng nhập
        /// Ngược lại đã đăng nhập rồi thì gia hạn thêm thời gian cookie
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            // Nếu phát hiện trang vào bằng Token mà không thông qua đăng nhập
            // Thì sẽ Authen bằng Token
            var token = this.Query("token");
            if(token.IsNotNull()) PortalContext.Session.Authen(token);

            if (!PortalContext.Session.IsLoging) Response.Redirect(UrlHelper.Login, true);
            else PortalContext.Session.ExtendTimeCookie();

        }
        public void LoadBox()
        {
            var box = ControlBase.DoLoad(Type.GetType(this.Query<string>("boxtype")));
            box.InitData();
            this.SetData("BoxContent", box.Html);
        }
        public void Logout()
        {
            PortalContext.Session.SignOut();
            ResponseMessage.SetTimeout($"window.location = '{UrlHelper.Login}'", 100);
            throw new EndException();
        }
        public void LoadMapConfig()
        {
            //var userConfig = UserConfig.GetByUserId(PortalContext.CurrentUser.User.UserId);
            //var companyConfig = PortalContext.Config.OfCore;

            this.SetData("MapConfig", new
            {
                
            });
        }
        public void ChangeLanguage() => PortalContext.CurrentUser.SaveConfig(config => config.LanguageId = this.Query<int>("LanguageId"));
        public void ChangeTheme()    => PortalContext.CurrentUser.SaveConfig(config => config.Theme = this.Query("Theme"));
    }
}