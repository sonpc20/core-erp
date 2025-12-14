using Core.Business.Entities;
using Core.Settings;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Companies
{
    [Js("/Web/Projects/Core/Companies/ManageCompanies.js")]
    [ManageModulePers(Add = Per.P_21, Edit = Per.P_22, Delete = Per.P_23)]
    public partial class ManageCompanies : GridModule<Company, Company.DataSource>
    {
        protected override void OnCreateQuery(Company.DataSource query)
        {
            query.ParentId = PortalContext.CurrentUser.CurrentCompanyId == BackendSetting.CompanyFullPermission ? 0 : PortalContext.CurrentUser.CurrentCompanyId;
        }

        protected override void AfterDelete(DataDelete<Company> data)
        {
            new Company.DataSource { ParentId = data.Entity.CompanyId }.Delele(data.Service);
        }
    }
}