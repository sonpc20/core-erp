using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Core.Web
{
    public interface IGlobal
    {
        void Application_Start();
        void Application_BeginRequest();
    }

    public class WebGlobal : HttpApplication
    {
        private static List<IGlobal> CreateGlobal() => ConfigurationManager.AppSettings["Global"].WhenEmpty(() => "Core.Sites.Libraries.Utilities.DefaultGlobal,Core.Sites.Libraries@Core.Sites.Libraries.Utilities.ApiGlobal,Core.Sites.Libraries").Split('@').Select(t =>
        {
            try { return t.CreateInstance<IGlobal>(); }
            catch { return null; }
        }).Where(t => t != null).ToList();
        private static readonly List<IGlobal> globals = CreateGlobal();
        protected void Application_Start() => globals.ForEach(g => g.Application_Start());

        protected void Application_End(object sender, EventArgs e) { }

        protected void Application_BeginRequest(object sender, EventArgs e) => globals.ForEach(g => g.Application_BeginRequest());
        protected virtual void Application_EndRequest(object sender, EventArgs e) { }

        protected void Application_AcquireRequestState(object sender, EventArgs e) { }
        protected void Application_AuthenticateRequest(object sender, EventArgs e) { }

        protected void Session_Start(object sender, EventArgs e) { }
        protected void Session_End(object sender, EventArgs e) { }

        protected void Application_Error(object sender, EventArgs e)
        {
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
                HttpContext.Current.Session["GetLastError"] = Server.GetLastError();
        }
    }
}