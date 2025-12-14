using Core.Business.Entities;
using Core.Sites.Apps.Web.Projects.Core.CompanyBranches;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    [SelectFireField(nameof(CompanyBranch.CompanyBranchId))]
    public class CompanyBranchInput : SSelectInput<CompanyBranch, CompanyBranchInput>.SourceForCompany<CompanyBranch.Query>
    {
        protected override string Module => nameof(ManageCompanyBranches);

        protected bool notNeedCheckPer { set; get; }
        public CompanyBranchInput NotNeedCheckPer(bool notNeedCheckPer = true) => Chain(t => t.notNeedCheckPer = notNeedCheckPer);

        protected override void OnBeforeRender()
        {
            if (notNeedCheckPer) return;
            if (!PortalContext.HasPers(Per.P_74)) Options(op => op.Enabled(false));
        }
    }
}