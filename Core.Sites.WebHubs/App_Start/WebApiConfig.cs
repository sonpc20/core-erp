
using System.Web.Http;
namespace Core.Sites.WebHubs
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            config.EnableCors();
            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );



            //config.Routes.IgnoreRoute("signalR1", "signalr/negotiate");
            //config.Routes.IgnoreRoute("signalR2", "signalr/negotiate");
        }
    }
}
