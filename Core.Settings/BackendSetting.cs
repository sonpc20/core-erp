using Core.Extensions;

namespace Core.Settings
{
    public class BackendSetting
    {
        public static int CompanyFullPermission = "CompanyFullPermission".GetSetting().WhenEmpty(() => "1").To<int>();
        public static int UserIdAdmin = 1;
        public static int Language = "Language".GetSetting().WhenEmpty(() => "2").To<int>();
    }
}