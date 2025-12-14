using Core.Business;
using Core.Business.Entities;
using Core.Business.Services;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Web.WebBase;
namespace Core.Sites.Libraries.Helpers
{
    public static class IDataSourceFilterOrgHelper
    {
        public static void FillFilterOrg(this IQueryFilterUBD source)
        {
            var canViewAll = PortalContext.HasPers(Per.P_74);
            if (canViewAll) return;
            
            var jobTitleUser = PortalContext.CurrentUser.JobTitle ?? throw new Error(Const.CORE_33);

            source.As<IQueryFilterOrgRequireBranch>(s => s.RequireCompanyBranchId = true);
            source.As<IQueryFilterOrgRequireBranch>       (s => s.CompanyBranchId        = jobTitleUser.CompanyBranchId);

            if (!jobTitleUser.HeadOfBranch)
            {
                source.As<IQueryFilterOrgRequireDepartment>(s => s.RequireDepartmentId = true);
                source.As<IQueryFilterOrgDepartment>       (s => s.DepartmentId        = jobTitleUser.DepartmentId);                
            }

            if (!jobTitleUser.HeadOfDepartment)
            {
                source.As<IQueryFilterOrgRequireUser>(s => s.RequireUserId = true);
                source.As<IQueryFilterOrgUser>       (s => s.UserId        = PortalContext.CurrentUser.User.UserId);
            }
        }
    }
}