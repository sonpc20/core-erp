using Core.Business;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.StwLicense;
using Core.Utility;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Core.Sites.Libraries
{
    public static partial class AppSetting
    {
        private const string     PwdChars          = "UkdYRjczcDlGVmdjQ2N1VHhzNUc3YkhvWGVOalptWVRwSHIzZHVqemZ4RTIzd3F0NXRYRW5xNzB5cjQ1ekZFTWNMakJiZWlGVStJWENOaVlCRFhIYjdzR0t4OFh4VHJnUDJsaURtMmRLeTlOcDNjS2cyTmdGVk5uSmdYWFY4aS9GZVhOK2sxeWM5L1UyOTNsa0Urek03eW5wbmM5MXdDT1ZsZ2t1SkErNVhzPUBQcUZhTW52eHExNXhrN2d4VkwvWVVnPT0=";
        public static string     PasswordSuper     = "PasswordSuper"    .GetSetting().WhenEmpty(() => PwdChars).Decrypt();

        public static string     Domain            = "Domain"           .GetSetting().WhenEmpty(() => string.Empty);
        public static string     DomainPartner     = "DomainPartner"    .GetSetting().WhenEmpty(() => string.Empty);

        public static string     Extension         = "Extension"        .GetSetting().WhenEmpty(() => "html");
        public static string     Project           = "Project"          .GetSetting().WhenEmpty(() => "Apps");
        public static string     InternalToken     = "InternalToken"    .GetSetting().WhenEmpty(() => "3D9WUvIk#mPY4t)SeA&7M0Ah");
        public static IHubHelper HubHelper         = "HubHelper"        .GetSetting().WhenEmpty(() => "Core.Sites.Hubs.HubHelper,Core.Sites.Hubs").CreateInstance<IHubHelper>();
        public static IContext   Context           = "Context"          .GetSetting().WhenEmpty(() => "Core.Sites.Libraries.Business.ContextFromPortalContext,Core.Sites.Libraries").CreateInstance<IContext>();
        public static string     TypeWebsiteConfig = "TypeWebsiteConfig".GetSetting().WhenEmpty(() => string.Empty);

        public static string     MainDb            = "MainDb"           .GetSetting().WhenEmpty(() => string.Empty);
        public static string     HubServer         = "HubServer"        .GetSetting().WhenEmpty(() => string.Empty);
        public static bool       UseWebCenter      = "UseWebCenter"     .GetSetting().WhenEmpty(() => "1").To<bool>();


        public static List<Assembly> assemblies = null;
        public static List<Assembly> Assemblies
        {
            get
            {
                if (assemblies == null)
                {
                    try
                    {
                        var cc = "Assemblies".GetSetting().WhenNull(() => "Core.Sites.Apps").Split(',').Where(a => a.IsNotNull()).ToList();
                        assemblies = cc.Select(a =>
                        {
                            try { return Assembly.Load(a); }
                            catch { return null; }
                        }).Where(a => a != null).ToList();
                    }
                    catch { }
                }
                return assemblies;
            }
        }

        public static ILicense License = Singleton<CoreLicenseFactory>.Inst.Get();

        // Danh sách tất cả menu.config cần được load
        public static List<string> MenuConfig = "MenuConfig".GetSetting().WhenEmpty(() => "Menu").Split(',').Where(m => m.IsNotNull()).ToList();
    }
}