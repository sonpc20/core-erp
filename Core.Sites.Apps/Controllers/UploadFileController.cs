using Core.Api.Drivers.Web.Entities;
using Core.Sites.Libraries.Business;
using System;
using Core.Extensions;
using Core.Utility;
using System.IO;
namespace Core.Sites.Apps.Controllers
{
    public class UploadFileController : ApiController<UploadFile.Request, UploadFile.Response>.Authen
    {
        protected override void OnFillResponse(UploadFile.Request request, UploadFile.Response response)
        {
            var bytes = Convert.FromBase64String(request.Base64.Substring(request.Base64.IndexOf(",") + 1));
                        
            var fileName = $"{AAAABBBCCCC.RenderKeyRandom(10)}.png";
            var path = $"/Web/Resources/Uploaded/{PortalContext.CurrentUser.CurrentCompanyId}/images/{DateTime.Today.Year}/{DateTime.Today.Month.AddZero()}/{DateTime.Today.Day.AddZero()}/";
            var pathServer = path.MapServer();
            if (!Directory.Exists(pathServer)) Directory.CreateDirectory(pathServer);
            pathServer = $"{pathServer}{fileName}";
            File.WriteAllBytes(pathServer, bytes);

            response.Path = $"{path}{fileName}";
        }
    }
}