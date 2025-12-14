using System;
using System.Configuration;
using System.Web;

namespace Core.Sites.Maintenance
{
    public class Global : HttpApplication
    {
        public static string SiteUrl = ConfigurationManager.AppSettings["SiteUrl"];

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var url = Request.Url.AbsolutePath.ToLower();
            if (url == "/services/ajax.aspx" || url == "/services/ping.aspx") return;

            Response.Clear();
            Response.Redirect($"~/{SiteUrl}");
            Response.End();
        }
    }
}