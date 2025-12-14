using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Utility;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Controls
{
    [Js("/Web/Controls/FormLogin.js")]
    [Module]
    public partial class FormLogin : PortalModule<FormLogin.Option>
    {
        public class Option
        {
            [PropertyInfo(Name = "Tài khoản")]                  public string UserName      { set; get; }
            [PropertyInfo(Name = "Mật khẩu"), ValidatorRequire] public string EnterPassword { set; get; }
                                                                public string Avatar        { set; get; }
                                                                public string SessionId     { set; get; }
        }

        protected Company Company { set; get; }

        protected override void OnInitData()
        {
            var userEncrypt = this.Query("sessionId").Deserialize<PortalContext.Encryt>();
            Company = new Company { CompanyId = userEncrypt.CompanyId_1 };
            Company.GetByKey();

            Entity = new Option { };

            var user = PortalContext.Session.GetByKey(userEncrypt.UserId_1);
            Entity.UserName = user.UserName;
            Entity.Avatar   = user.Avatar;

            "Đăng nhập".Translate().Set("ButtonTitle");
        }

        [AjaxRequestConditionNotNeedLogin]
        public void Get()
        {
            AppSetting.License.LoadModuleByName("FormLogin", null);
            "Hết phiên làm việc. Vui lòng đăng nhập lại".Translate().Set("Title");
        }

        [AjaxRequestConditionNotNeedLogin]
        public void Login([NeedValidate] Option option)
        {
            if (PortalContext.Session.Authen(option.SessionId, option.EnterPassword)) Set("sessionId", PortalContext.UserEncryt);
            else throw new Error(Const.MS142);
        }

        public void Logout()
        {
            PortalContext.Session.SignOut();
            AppSetting.License.LoadModuleByName("FormLogin", null);
            "Đã khóa màn hình. Xin hẹn gặp lại...".Translate().Set("Title");
        }
    }
}