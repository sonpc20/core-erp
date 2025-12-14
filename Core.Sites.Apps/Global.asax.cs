using Core.Sites.Libraries.Business;
using Core.Web;
using System;

namespace Core.Sites.Apps
{
    public class Global : WebGlobal
    {
        //private readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected override void Application_EndRequest(object sender, EventArgs e) => PortalContext.ApiToServer.SendNewLabel();
        //protected override void Application_SetSSL()
        //{
        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //    ServicePointManager.Expect100Continue = false;
        //    ServicePointManager.DefaultConnectionLimit = 1024;
        //    ServicePointManager.CheckCertificateRevocationList = false;
        //    ServicePointManager.MaxServicePoints = 100;
        //}

        //protected void Application_Error(object sender, EventArgs e)
        //{
        //    Exception ex = Server.GetLastError();
        //}
    }
}