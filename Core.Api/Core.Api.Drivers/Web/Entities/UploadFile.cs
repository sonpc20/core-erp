using Core.Web.Api;

namespace Core.Api.Drivers.Web.Entities
{
    public class UploadFile
    {
        public class Request : RequestBase
        {
            public string Base64 { get; set; }
        }

        public class Response : ResponseBase
        {
            public string Path { set; get; }
        }
    }
}