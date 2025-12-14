using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Business.Services;
using Core.Extensions;
using Core.Sites.Apps.Web.Projects.Core.Configs;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using System.Collections.Generic;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.Accounts
{
    [ManageModulePers(Add = Per.P_161, Edit = Per.P_162, Delete = Per.P_163)]
    public partial class ManageAccounts : GridModule<Account, ManageAccounts.Query>, IFormInitDataFirst
    {
        public string Title   => "Tài chính - Tài khoản kế toán";
        public string Icon    => "bi bi-file-earmark-text";
        public bool   CanCopy => HasPers(Per.P_160);
        public bool   NotYet  => true; //new Account.Query { CompanyId = PortalContext.CurrentUser.CurrentCompanyId }.GetFirst().IsNull();
        public void Copy()
        {
            
        }

        public class Query : Query<Account>.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public ObjectType ObjectType { set; get; }
            protected override List<Account> GetEntities() => new Account.Tree.With { Data = base.GetEntities() }.GetInTreeView();
        }
    }
}