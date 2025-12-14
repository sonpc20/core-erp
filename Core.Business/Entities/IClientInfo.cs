namespace Core.Business.Entities
{
    public interface IClientInfo : IClientId
    {
        int CompanyId { set; get; }
    }
}