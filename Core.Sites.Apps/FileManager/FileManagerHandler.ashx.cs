using Core.Extensions;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace Core.Sites.Apps.FileManager
{
    public class FileManagerHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            var operation = new PhysicalFileProvider();
            var type = context.Request.QueryString["type"]; if (type.IsNull()) type = "images";
            var resource = FilePathHelper.GetUserResource(type);
            operation.RootFolder(resource.PhysicalPath);
            operation.SetAllowedExtension(resource.AllowedExtensions);
            operation.SetVirtualPath(resource.VirtualPath.TrimStart('!'));

            context.Response.ContentType = "application/json; charset=utf-8";

            if (context.Request.HttpMethod != "POST")
            {
                context.Response.StatusCode = 405; // Method Not Allowed
                context.Response.End();
                return;
            }

            // Đọc dữ liệu JSON body
            string jsonBody;
            using (var reader = new StreamReader(context.Request.InputStream))
            {
                jsonBody = reader.ReadToEnd();
            }

            if (string.IsNullOrEmpty(jsonBody))
            {
                context.Response.StatusCode = 400;
                context.Response.Write("{\"error\":\"Empty request body\"}");
                return;
            }

            // Deserialize FileManagerDirectoryContent với Newtonsoft.Json (đơn giản, phổ biến hơn)
            var args = Newtonsoft.Json.JsonConvert.DeserializeObject<FileManagerDirectoryContent>(jsonBody);

            if (args == null)
            {
                context.Response.StatusCode = 400;
                context.Response.Write("{\"error\":\"Invalid request body\"}");
                return;
            }

            object result;

            // Xử lý FileOperations
            if (args.Action == "delete" || args.Action == "rename")
            {
                if ((string.IsNullOrEmpty(args.TargetPath)) && (args.Path == ""))
                {
                    var response = new FileManagerResponse { Error = new ErrorDetails { Code = "401", Message = "Restricted to modify the root folder." } };
                    result       = operation.ToCamelCase(response);
                    context.Response.Write(result.ToString());
                    return;
                }
            }
            operation.Response = context.Response;
            switch (args.Action)
            {
                case "read"   : result = operation.ToCamelCase(operation.GetFiles(args.Path, args.ShowHiddenItems));                                            break;
                case "delete" : result = operation.ToCamelCase(operation.Delete(args.Path, args.Names));                                                        break;
                case "copy"   : result = operation.ToCamelCase(operation.Copy(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData));      break;
                case "move"   : result = operation.ToCamelCase(operation.Move(args.Path, args.TargetPath, args.Names, args.RenameFiles, args.TargetData));      break;
                case "details": result = operation.ToCamelCase(operation.Details(args.Path, args.Names, args.Data));                                            break;
                case "create" : result = operation.ToCamelCase(operation.Create(args.Path, args.Name));                                                         break;
                case "search" : result = operation.ToCamelCase(operation.Search(args.Path, args.SearchString, args.ShowHiddenItems, args.CaseSensitive));       break;
                case "rename" : result = operation.ToCamelCase(operation.Rename(args.Path, args.Name, args.NewName, false, args.ShowFileExtension, args.Data)); break;
                default       : result = "{}";                                                                                                                  break;
            }

            context.Response.Write(result.ToString());
        }

        public bool IsReusable => false;
    }
}