using Core.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Web;
using System.Web.SessionState;

namespace Core.Sites.Apps.FileManager
{
    public class DownloadHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            var operation = new PhysicalFileProvider();
            var type = context.Request.QueryString["type"]; if (type.IsNull()) type = "images";
            var resource = FilePathHelper.GetUserResource(type);
            operation.RootFolder(resource.PhysicalPath);
            operation.SetAllowedExtension(resource.AllowedExtensions);

            string downloadInput = context.Request["downloadInput"];
            if (string.IsNullOrEmpty(downloadInput))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("{\"error\":\"Missing downloadInput parameter.\"}");
                return;
            }

            try
            {
                var options = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };

                FileManagerDirectoryContent args = JsonConvert.DeserializeObject<FileManagerDirectoryContent>(downloadInput, options);

                if (args == null)
                {
                    context.Response.StatusCode = 400;
                    context.Response.Write("{\"error\":\"Invalid downloadInput.\"}");
                    return;
                }

                //var result = operation.Download(args.Path, args.Names, args.Data);

                //// Nếu result là FileStreamResult trong Core thì bên WebForms phải trả file trực tiếp.
                //// Syncfusion PhysicalFileProvider.Download() trong WebForms có thể trả FileResult hoặc Stream
                //// Nếu bạn muốn trả file, bạn phải làm thủ công.

                //if (result is FileStream fsr)
                //{
                //    // Không có FileStreamResult trong WebForms, bạn phải tự gửi file
                //    context.Response.ContentType = "application/octet-stream";
                //    context.Response.TransmitFile(fsr.FileName);
                //    context.Response.End();
                //}
                //else if (result is FileManagerResponse fmr)
                //{
                //    context.Response.ContentType = "application/json; charset=utf-8";
                //    context.Response.Write(JsonConvert.SerializeObject(fmr));
                //}
                //else
                //{
                //    // Mặc định trả json
                //    context.Response.ContentType = "application/json; charset=utf-8";
                //    context.Response.Write(JsonConvert.SerializeObject(result));
                //}
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                context.Response.Write("{\"error\":\"" + ex.Message + "\"}");
            }
        }

        public bool IsReusable => false;
    }
}