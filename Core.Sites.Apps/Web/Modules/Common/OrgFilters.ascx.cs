using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Modules.Common
{
    public partial class OrgFilters : PortalModule<Empty>
    {
        public OrgFilters() => UseModuleTypeAction = false;

        public int     DepartmentId          { set; get; }
        public bool    DepartmentDisabled    { set; get; }
                                             
        public int     CompanyBranchId       { set; get; }
        public bool    CompanyBranchDisabled { set; get; }
                       
        public int     UserId                { set; get; }
        public bool    UserDisabled          { set; get; }
                       
        protected bool CanViewCompanyBranch  { set; get; }
        protected bool CanViewDepartment     { set; get; }

        private JobTitleUser.ItemOnlyId jobTitleUser = null;
        protected JobTitleUser.ItemOnlyId JobTitleUser
        {
            get
            {
                if (jobTitleUser == null) jobTitleUser = PortalContext.CurrentUser.JobTitle;
                return jobTitleUser;
            }
        }

        protected override void OnInitData()
        {
            CanViewCompanyBranch = HasPers(Per.P_74);
            CanViewDepartment    = CanViewCompanyBranch || JobTitleUser.HeadOfBranch;
        }
    }
}