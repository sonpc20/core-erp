using Core.Web;
using Core.Web.Api;
using System.Web.Http;

namespace Core.Sites.Libraries.Utilities
{
    public class ApiGlobal : IGlobal
    {
        public void Application_BeginRequest() { }
        public void Application_Start() => GlobalConfiguration.Configure(WebApiConfig.Register);
    }
}