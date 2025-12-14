using Core.Web.Api;

namespace Core.Api.Drivers.WebHub.Entities
{
    public class Test
    {
        public class Request
        {
            public string Abc { set; get; }
        }
        public class Response : ResponseBase
        {

        }
    }
}