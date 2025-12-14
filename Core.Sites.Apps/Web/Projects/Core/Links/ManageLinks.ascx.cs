using Core.Business.Entities;
using Core.Business.Enums;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Links
{
    [Js("/Web/Projects/Core/Links/ManageLinks.js")]
    [ManageModulePers(Add = Per.P_121, Edit = Per.P_122, Delete = Per.P_123)]
    public partial class ManageLinks : GridModule<Link, Link.DataSource>
    {
        [SetData] public string BySystemTitle { set; get; } = "Thuộc hệ thống".Translate();

        protected override void OnInitData()
        {
            if (OpenFrom == From.Popup) "Thư viện hữu ích".Translate().Set("Title");
        }

        protected override void OnCreateQuery(Link.DataSource query)
        {
            query.IsCompanyAdmin = PortalContext.CurrentUser.IsCompanyAdmin;
        }
    }
}