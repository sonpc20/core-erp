using Core.Sites.Libraries.Business;
using Core.Web.WebBase;
namespace Core.Sites.Libraries.Utilities.Sites
{
    public class RewriteAspx : RewriteBase
    {
        public override string GetMatchingRewrite(string urlGetten, string url1)
        {
            PortalContext.CurrentPage = PortalContext.Page.GetPage(urlGetten, PortalContext.Session.SessionType);
            if (PortalContext.CurrentPage.UrlData != null) return PortalContext.CurrentPage.UrlData.Url;
            return string.Empty;
        }
    }
}