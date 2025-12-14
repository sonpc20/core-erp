namespace Core.Business.Entities
{
    public interface ICompanyValidate
    {
        int CompanyId { set; get; }
    }
    public interface ICompanyNeedDefault : ICompanyValidate { }
}