using Core.Business.Entities;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    public class JobTitleInput : SSelectInput<JobTitle, JobTitleInput>.SourceForCompany<JobTitle.Query>
    {
        [SelectData("CompanyBranchId")]
        protected int companyBranchId
        {
            set => Query.CompanyBranchId = value;
            get => Query.CompanyBranchId;
        }
        public JobTitleInput CompanyBranchId(int companyBranchId) => Chain(t => t.companyBranchId = companyBranchId);

        [SelectData("DepartmentId")]
        protected int departmentId
        {
            set => Query.DepartmentId = value;
            get => Query.DepartmentId;
        }
        public JobTitleInput DepartmentId(int departmentId) => Chain(t => t.departmentId = departmentId);

        [SelectData("NeedDepartment")]
        protected bool needDepartment
        {
            set => Query.NeedDepartment = value;
            get => Query.NeedDepartment;
        }
        public JobTitleInput NeedDepartment(bool needDepartment = true) => Chain(t => t.needDepartment = needDepartment);
    }
}