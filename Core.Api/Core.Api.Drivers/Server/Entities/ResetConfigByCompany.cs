using Core.Web.Api;

namespace Core.Api.Drivers.Server.Entities
{
    public class ResetConfigByCompany
    {
        public class Request
        {
            public int CompanyId { set; get; }
        }

        public class Response : ResponseBase
        {

        }
    }
}