using Core.Attributes;
using Core.Extensions;
using Core.Sites.Apps.Logins;
using Core.Sites.Apps.Logins.AiDuLich;
using Core.Sites.Apps.Logins.FormV2;
using Core.Sites.Apps.Logins.FormV3;
using Core.Sites.Apps.Logins.Material;
using Core.Sites.Apps.Logins.Stway;
using Core.Sites.Libraries.Business;
using Core.Web.WebBase;
using System;
using System.Web.UI;

namespace Core.Sites.Apps
{
    public partial class Login : Page
    {
        public string BgImage { set; get; } = PortalContext.GlobalConfig.Config.PageLoginConfig.BgImagePageLogin.IsNull() ? "/Logins/Stway/images/b2.jpg" : PortalContext.GlobalConfig.Config.PageLoginConfig.BgImagePageLogin;

        [AjaxRequestConditionNotNeedLogin] public void LoadNotification() { }

        protected override void OnPreInit(EventArgs e)
        {
            linkShortcut.Href = PortalContext.GlobalConfig.Config.Favico;

            var form = (LoginForm)PortalContext.GlobalConfig.Config.PageLoginConfig.LoginUI;

            var typeLogin = form.GetFieldInfo<LoginForm, LoginFormAttribute>().Form;
            LoginBase controlLogin = ControlBase.DoLoad(typeLogin) as LoginBase;
            plc.Controls.Add(controlLogin);
            plcHeaderLogin.Controls.Add(controlLogin.GetControlHeader());
        }
    }

    public enum LoginForm : byte
    {
        [LoginForm(Name = "Trang login Material", Form = typeof(LoginMaterial))] LoginMaterial = 0,
        [LoginForm(Name = "Trang login logo Ai",  Form = typeof(LoginAiDuLich))] LoginAiDuLich = 1,
        [LoginForm(Name = "Trang login Stway",    Form = typeof(LoginStway))]    LoginStway    = 2,
        [LoginForm(Name = "Trang login FormV3",   Form = typeof(LoginFormV3))]   LoginFormV3   = 3,
        [LoginForm(Name = "Trang login FormV2",   Form = typeof(LoginFormV2))]   LoginFormV2   = 4,
    } 
    public class LoginFormAttribute : FieldInfoAttribute
    {
        public Type Form { set; get; }
    }
}