using Core.Web.Api;

namespace Core.Api.Drivers.Server.Entities
{
    public class ReloadPermissionOfUser
    {
        public class Request
        {
            public int CompanyId { set; get; }
            public int UserId { set; get; }
        }

        public class Response : ResponseBase { }
    }
}