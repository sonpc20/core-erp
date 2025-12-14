using Core.Api.Drivers.Web;
using Core.Api.Drivers.Web.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.WebHubs.Utilities
{
    public class FileHelper
    {
        public static string Upload(int userId, string base64) => new WebDriver { BaseUrl = AppSetting.Domain, UserId = userId }.UploadFile(new UploadFile.Request { Base64 = base64 }).Path;
        public static string Upload(string base64) => Upload(PortalContext.CurrentUser.User.UserId, base64);
    }
}