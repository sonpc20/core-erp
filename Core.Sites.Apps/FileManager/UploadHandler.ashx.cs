using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace Core.Sites.Apps.FileManager
{
    public class UploadHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            var operation = new PhysicalFileProvider();
            var type = context.Request.QueryString["type"]; if (type.IsNull()) type = "images";
            var resource = FilePathHelper.GetUserResource(type);
            operation.RootFolder(resource.PhysicalPath);
            operation.SetAllowedExtension(resource.AllowedExtensions);

            context.Response.ContentType = "application/json; charset=utf-8";

            string path = context.Request["path"] ?? "";
            string action = context.Request["action"] ?? "";
            long size = 0;
            long.TryParse(context.Request["size"], out size);

            try
            {
                var files = context.Request.Files;
                
                if (files == null || files.Count == 0)
                {
                    context.Response.StatusCode = 400;
                    context.Response.Write("{\"error\":\"No files uploaded.\"}");
                    return;
                }

                var aFiles = new List<HttpPostedFile> { };

                // Kiểm tra folder con nếu có
                foreach (string key in files)
                {
                    HttpPostedFile file = files[key]; aFiles.Add(file);
                    string[] folders = file.FileName.Split('/');

                    if (folders.Length > 1)
                    {
                        string currentPath = path;
                        for (int i = 0; i < folders.Length - 1; i++)
                        {
                            string newDir = Path.Combine(resource.PhysicalPath, currentPath.Replace('/', '\\'), folders[i]);
                            if (Path.GetFullPath(newDir) != (Path.GetDirectoryName(newDir) + Path.DirectorySeparatorChar + folders[i]))                            
                                throw new UnauthorizedAccessException("Access denied for Directory-traversal");                            

                            if (!Directory.Exists(newDir))
                            {
                                var respCreate = operation.Create(currentPath, folders[i]);
                            }

                            currentPath = currentPath.TrimEnd('/') + "/" + folders[i];
                        }
                    }
                }


                // Upload file(s)
                FileManagerResponse uploadResponse = operation.Upload(path, aFiles, action);

                if (uploadResponse.Error != null)
                {
                    context.Response.StatusCode = Convert.ToInt32(uploadResponse.Error.Code);
                    context.Response.Write(JsonConvert.SerializeObject(uploadResponse));
                }
                else
                {
                    context.Response.Write(JsonConvert.SerializeObject(uploadResponse));
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 417;
                var err = new
                {
                    Code = "417",
                    Message = "Access denied for Directory-traversal",
                    Details = ex.Message
                };
                context.Response.Write(JsonConvert.SerializeObject(err));
            }
        }

        public bool IsReusable => false;
    }
}