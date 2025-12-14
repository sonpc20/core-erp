using Core.Attributes;
using Core.Attributes.Validators;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Users
{
    [Module]
    [Js("/Web/Projects/Core/Users/FormGotoUser.js")]    
    public partial class FormGotoUser : PortalModule<FormGotoUser.GotoInfo>, IAjax
    {
        [SetData] public string Title       { set; get; } = "Đăng nhập thay người dùng".Translate();
        [SetData] public string LoginTitle  { set; get; } = "Đăng nhập".Translate();
        [SetData] public string LogoutTitle { set; get; } = "Đăng xuất".Translate();

        protected override void OnInitData() => this.SetData("InOtherUser", PortalContext.Session.IAccountInfo.User_2() != 0);

        protected int CurrentCompanyId
        {
            get
            {
                var                 companyId = PortalContext.Session.IAccountInfo.CompanyId_2();
                if (companyId == 0) companyId = PortalContext.Session.IAccountInfo.CompanyId_1();
                return companyId;
            }
        }

        public void Goto()
        {
            this.ParseParamTo<GotoInfo>(true).Goto();
            Callback();
        }

        public void UnGoto()
        {
            PortalContext.Session.IAccountInfo.UnGoto();
            Callback();
        }

        private void Callback()
        {
            PortalContext.Session.ExtendTimeCookie();
            Set("UrlHome", CacheMenu.GetData().LoadMenuOfCurrentUser().FirstOrDefault()?.MenuUrl);
        }

        public class GotoInfo
        {
            [PropertyInfo(Name = "Công ty"),    ValidatorDenyValue(0)] public int CompanyId { set; get; }
            [PropertyInfo(Name = "Người dùng"), ValidatorDenyValue(0)] public int UserId    { set; get; }

            public void Goto() => PortalContext.Session.IAccountInfo.Goto(CompanyId, UserId);
        }
    }
}