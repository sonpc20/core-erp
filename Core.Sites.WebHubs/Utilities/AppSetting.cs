using Core.Extensions;

namespace Core.Sites.WebHubs.Utilities
{
    public class AppSetting
    {        
        public static string Domain = "Domain".GetSetting().WhenEmpty(() => string.Empty);
    }
}