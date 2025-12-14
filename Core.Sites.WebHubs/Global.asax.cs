using System;
using System.Web;
using System.Web.Http;
using Core.Sites.Libraries.Business;

namespace Core.Sites.WebHubs
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start()
        {
            PortalContext.ApiToServer = new ApiToServer.Server { }; // WebHub phải khơi ApiToServer thông qua đường
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
        protected void Application_PreSendRequestHeaders(object source, EventArgs e)
        {
            if (Request.UrlReferrer == null) return;

            Response.Headers.Remove("Access-Control-Allow-Origin");
            Response.Headers.Remove("Access-Control-Allow-Credentials");

            Response.AddHeader("Access-Control-Allow-Credentials", "true");
            Response.AddHeader("Access-Control-Allow-Origin", Request.UrlReferrer.GetLeftPart(UriPartial.Authority));
        }
    }
}