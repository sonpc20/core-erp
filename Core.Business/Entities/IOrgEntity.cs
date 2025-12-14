namespace Core.Business.Entities
{
    public interface IOrgEntityBranch
    {
        int CompanyBranchId { set; get; }
    }

    public interface IOrgEntityDepartment
    {
        int DepartmentId { set; get; }
    }

    public interface IOrgEntity : IOrgEntityBranch, IOrgEntityDepartment
    {   
        
    }
}