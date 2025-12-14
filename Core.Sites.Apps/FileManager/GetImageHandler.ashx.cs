using Core.Extensions;
using System;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace Core.Sites.Apps.FileManager
{
    public class GetImageHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            var operation = new PhysicalFileProvider();
            var type = context.Request.QueryString["type"]; if (type.IsNull()) type = "images";
            var resource = FilePathHelper.GetUserResource(type);
            operation.RootFolder(resource.PhysicalPath);
            operation.SetAllowedExtension(resource.AllowedExtensions);

            string path = context.Request["path"];
            string id = context.Request["id"];
            bool allowCompress = false; // hoặc lấy từ query param
            ImageSize size = null;

            try
            {
                var result = operation.GetImage(path, id, allowCompress, size, null);

                // operation.GetImage trả về FileStreamResult trên Core, bạn phải tự gửi file
                if (result is FileStream fsr)
                {
                    //context.Response.ContentType = fsr;
                    //context.Response.TransmitFile(fsr.FileName);
                    context.Response.End();
                }
                //else if (result is FileManagerResponse fmr)
                //{
                //    context.Response.ContentType = "application/json; charset=utf-8";
                //    context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(fmr));
                //}
                else
                {
                    context.Response.StatusCode = 404;
                    context.Response.Write("{\"error\":\"Image not found\"}");
                }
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