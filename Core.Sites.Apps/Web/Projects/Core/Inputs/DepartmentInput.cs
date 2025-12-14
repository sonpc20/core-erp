using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    [SelectFireField(nameof(Department.DepartmentId))]
    public class DepartmentInput : SSelectInput<Department, DepartmentInput>.SourceForCompany<Department.Query>
    {
        [SelectData("CompanyBranchId")] protected int companyBranchId 
        { 
            set => Query.CompanyBranchId = value; 
            get => Query.CompanyBranchId; 
        }
        public DepartmentInput CompanyBranchId(int companyBranchId) => Chain(t => t.companyBranchId = companyBranchId);

        [SelectData("NeedBrand")] protected bool needBranch
        {
            set => Query.NeedBrand = value;
            get => Query.NeedBrand;
        }
        public DepartmentInput NeedBranch(bool needBranch = true) => Chain(t => t.needBranch = needBranch);

        protected bool notNeedCheckPer { set; get; }
        public DepartmentInput NotNeedCheckPer(bool notNeedCheckPer = true) => Chain(t => t.notNeedCheckPer = notNeedCheckPer);

        protected override void OnBeforeRender()
        {
            if (notNeedCheckPer) return;

                     var enable = PortalContext.HasPers(Per.P_74);
            if (!enable) enable = PortalContext.CurrentUser.JobTitle.HeadOfBranch;
            Options(op => op.Enabled(enable));
        }
    }
}