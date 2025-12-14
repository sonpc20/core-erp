using Core.Web.Api;

namespace Core.Api.Drivers.Server.Entities
{
    public class ResetConfigByCore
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