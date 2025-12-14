namespace Core.Business.Services
{
    public interface IQueryFilterUBD { }

    public interface IQueryFilterOrgUser : IQueryFilterUBD
    {
        int UserId { set; get; }
    }
    public interface IQueryFilterOrgBranch : IQueryFilterUBD
    {
        int CompanyBranchId { set; get; }
    }
    public interface IQueryFilterOrgDepartment : IQueryFilterUBD
    {
        int DepartmentId { set; get; }
    }
    public interface IQueryFilterOrg : IQueryFilterOrgUser, IQueryFilterOrgRequireBranch, IQueryFilterOrgDepartment { }

    public interface IQueryFilterOrgRequireUser : IQueryFilterOrgUser
    {
        bool RequireUserId { set; get; }
    }
    public interface IQueryFilterOrgRequireDepartment : IQueryFilterOrgDepartment
    {
        bool RequireDepartmentId { set; get; }
    }
    public interface IQueryFilterOrgRequireBranch : IQueryFilterOrgBranch
    {
        bool RequireCompanyBranchId { set; get; }
    }
    public interface IQueryFilterOrgRequire : IQueryFilterOrg, IQueryFilterOrgRequireUser, IQueryFilterOrgRequireDepartment, IQueryFilterOrgRequireBranch { }

    public static class IQueryFilterOrgRequireExtension
    {
        public static bool Ok (this IQueryFilterOrgRequire source)
            => (!source.RequireDepartmentId    || source.DepartmentId    > 0) &&
               (!source.RequireCompanyBranchId || source.CompanyBranchId > 0) &&
               (!source.RequireUserId          || source.UserId          > 0);
    }
    public static class IQueryFilterOrgRequireUserExtension
    {
        public static bool Ok(this IQueryFilterOrgRequireUser source) => !source.RequireUserId || source.UserId > 0;
    }
    public static class IQueryFilterOrgRequireDepartmentExtension
    {
        public static bool Ok(this IQueryFilterOrgRequireDepartment source) => !source.RequireDepartmentId || source.DepartmentId > 0;
    }
    public static class IQueryFilterOrgRequireBranchExtension
    {
        public static bool Ok(this IQueryFilterOrgRequireBranch source) => !source.RequireCompanyBranchId || source.CompanyBranchId > 0;
    }
}