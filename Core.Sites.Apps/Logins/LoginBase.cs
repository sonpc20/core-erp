using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Web.Extensions;
using Core.Web.WebBase;
using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Core.Sites.Apps.Logins
{
    public class LoginBase<THeader> : LoginBase where THeader : ControlBase
    {
        public const string LoginSuccessMessage = "Đăng nhập thành công. Đang tới trang quản trị ...";
        public const string LoginFailMessage    = "Tài khoản không hợp lệ";

        protected string BgBrand  { set; get; }
        protected string BgButton { set; get; }

        protected void Page_Load(object sender, EventArgs e)
        {
            var button = Controls.OfType<Button>().FirstOrDefault();
            button.Text = PortalContext.GetLabel("Đăng nhập");

            if (!Page.IsPostBack)
            {
                if (PortalContext.Session.IsLoging) { Response.Redirect(CacheMenu.GetData().LoadMenuOfCurrentUser().FirstOrDefault().MenuUrl); return; }

                UserName = Request.QueryString["RealUserName"];
                Password = Request.QueryString["RealPassword"];
                if (UserName.IsNotNull() && Password.IsNotNull()) DoLogin(sender, e);
            }

            BgBrand = PortalContext.GlobalConfig.Config.PageLoginConfig.ColorBrand;
            if (BgBrand.IsNull()) BgBrand = DefaultBgBrand;

            BgButton = PortalContext.GlobalConfig.Config.PageLoginConfig.ColorButton;
            if (BgButton.IsNull()) BgButton = DefaultBgButton;

            OnPageLoad();
        }

        protected virtual string DefaultBgBrand { get; }
        protected virtual string DefaultBgButton { get; }

        protected virtual void OnPageLoad() { }

        protected string UserName { set; get; } = string.Empty;
        protected string Password { set; get; } = string.Empty;

        protected void DoLogin(object sender, EventArgs e)
        {
            try
            {
                bool encryptPassword = true;
                var user = Request.ParseWithValidate<UserForLogin>(true); 

                var isValid = PortalContext.Session.Authen(user.RealUserName, user.RealPassword, encryptPassword);
                if (isValid)
                {
                    //PortalContext.CurrentUser.SaveConfig(config => config.LanguageId = Convert.ToInt32(dllLanguage.SelectedValue));
                    ResponseMessage.NotifySuccess(LoginSuccessMessage.Translate());
                    ResponseMessage.SetTimeout($"window.location.href = '{CacheMenu.GetData().LoadMenuOfCurrentUser().FirstOrDefault().MenuUrl}'", 1000);
                }
                else
                {
                    ResponseMessage.NotifyWarning(LoginFailMessage.Translate());
                }
            }
            catch (Exception ex)
            {
                if (ex.Is<IExceptionMessage>()) ResponseMessage.NotifyError(ex.Message.Translate().Frmat(ex.As<IExceptionMessage>().DataFormats));
                else                            ResponseMessage.NotifyError(ex.Message.Translate());
            }
        }

        public override Control GetControlHeader() => Control<THeader>.Create();
    }

    public abstract class LoginBase : ControlBase
    {
        public abstract Control GetControlHeader();
    }
}