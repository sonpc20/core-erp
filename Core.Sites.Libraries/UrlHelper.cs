using Core.Sites.Libraries.Business;
using Core.Web;

namespace Core.Sites.Libraries
{
    public class UrlHelper
    {
        public static readonly string Extension = $".{AppSetting.Extension}";        
        public static string UpdateInfoUser
        {
            get
            {
                switch (PortalContext.Session.SessionType)
                {
                    case SessionType.Partner: return $"FormUpdateUserOfPartner";
                    default: return $"FormUpdateUser";
                }
            }
        }

        public static string Login => "/Login.aspx";
        public static string GetUrl(string url) => $"/{url}{Extension}";
    }
}
// https://chatgpt.com/c/6909f138-a044-8323-bac5-4da8177203ac