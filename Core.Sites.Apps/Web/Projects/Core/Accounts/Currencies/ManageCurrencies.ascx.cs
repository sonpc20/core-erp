using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Extensions;
using Core.Sites.Apps.Web.Projects.Core.Configs;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.Currencies
{
    [ManageModulePers(Add = Per.P_141, Edit = Per.P_142, Delete = Per.P_143)]
    public partial class ManageCurrencies : GridModule<Currency, Currency.QueryBase.ForCompany>, IFormInitDataFirst
    {
        public string Title   => "Tài chính - Loại tiền tệ";
        public string Icon    => "bi bi-currency-exchange";
        public bool   CanCopy => HasPers(Per.P_140);
        public bool   NotYet  => new Currency.QueryBase.ForCompany { CompanyId = PortalContext.CurrentUser.CurrentCompanyId }.GetFirst().IsNull();

        public void Copy()
        {

        }
    }
}