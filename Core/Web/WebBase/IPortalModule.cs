using System;
using System.Collections.Specialized;
namespace Core.Web.WebBase
{
    public interface IPortalModule : IAjax
    {
        NameValueCollection CoreQuery { set; get; }
        void InitData();
        string Html { get; }
    }

    public class LicEvent
    {
        public Action<IPortalModule> BeforeInit { set; get; }
    }

    public interface ILicense
    {
        IPortalModule CreateModule_App(string query);
        void LoadModuleByControl_App();
        void LoadScriptByModule_App();

        // IPortalModule LoadModuleByControl_App_1(Action<IPortalModule> beforeInit = null);
        void LoadModuleByName(string module, LicEvent licE);
    }

    public interface ILicenseFactory
    {
        ILicense Get();
    }
}