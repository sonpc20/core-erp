using Core.Sites.Libraries.Business;
using Core.Web;

namespace Core.Sites.Libraries.Utilities
{
    public class DefaultGlobal : IGlobal
    {
        public void Application_BeginRequest() { }

        public void Application_Start()
        {
            log4net.Config.XmlConfigurator.Configure();

            // Configure Hangfire to use SQL Server storage
            // GlobalConfiguration.Configuration.UseSqlServerStorage(MainDb.ConnectionStringConfig);

            if (AppSetting.UseWebCenter)
            {
                PortalContext.WebCenter = new WebCenter { }; // Khởi tạo trên chính IIS
                PortalContext.ApiToServer = new ApiToServer.IIS { };
                PortalContext.WebCenter.Start();
            }
            else PortalContext.ApiToServer = new ApiToServer.Server { };
        }
    }
}