using Core.Sites.Libraries.Business;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Core.Sites.Apps.FileManager
{
    public static class FilePathHelper
    {
        public class TypeConfig
        {
            public string   FolderName        { get; set; }
            public string[] AllowedExtensions { get; set; } = new string[0];
            public long     MaxSize           { get; set; } = 52428800; // 50MB default
        }

        // DICTIONARY TĨNH: không tạo lại mỗi lần
        private static readonly Dictionary<string, TypeConfig> _configs = new Dictionary<string, TypeConfig>(StringComparer.OrdinalIgnoreCase)
            {
                ["images"] = new TypeConfig { FolderName = "Images", AllowedExtensions = new[] { "bmp", "gif", "jpeg", "jpg", "png", "webp", "avif" }, MaxSize = 52428800 },
                ["videos"] = new TypeConfig { FolderName = "Videos", AllowedExtensions = new[] { "mov", "mp3", "mp4", "mpc", "mpeg", "mpg" }, MaxSize = 0 },
                ["docs"]   = new TypeConfig { FolderName = "Docs",   AllowedExtensions = new[] { "doc", "docx", "xls", "xlsx", "ppt", "pptx", "pdf", "rar", "msg" }, MaxSize = 52428800 },
                ["excels"] = new TypeConfig { FolderName = "Excels", AllowedExtensions = new[] { "xls", "xlsx" }, MaxSize = 52428800 },
                ["flash"]  = new TypeConfig { FolderName = "Flash",  AllowedExtensions = new[] { "swf", "flv" }, MaxSize = 10485760 },
                ["files"]  = new TypeConfig { FolderName = "Files",  AllowedExtensions = new[] { "7z", "aiff", "asf", "avi", "bmp", "csv", "doc", "docx", "fla", "flv", "gif", "gz", "gzip", "jpeg", "jpg", "mid", "mov", "mp3", "mp4", "mpc", "mpeg", "mpg", "ods", "odt", "pdf", "png", "ppt", "pptx", "pxd", "qt", "ram", "rar", "rm", "rmi", "rmvb", "rtf", "sdc", "sitd", "swf", "sxc", "sxw", "tar", "tgz", "tif", "tiff", "txt", "vsd", "wav", "wma", "wmv", "xls", "xlsx", "zip", "msg", "psd", "ai" } }
            };

        public class ResourceInfo
        {
            public string   VirtualPath       { get; set; }   // cái trả cho client (có dấu !/ để dễ nhận biết)
            public string   PhysicalPath      { get; set; }  // mapped server path
            public string[] AllowedExtensions { get; set; }
            public long     MaxSize           { get; set; }
        }

        // Trả info cho user + type. Không khởi tạo array ntn mỗi lần.
        public static ResourceInfo GetUserResource(string resourceType)
        {
            if (string.IsNullOrWhiteSpace(resourceType)) resourceType = "files";
            if (!_configs.TryGetValue(resourceType.Trim(), out var cfg))
                cfg = _configs["files"];

            // Build base virtual path theo yêu cầu user-specific
            // Lưu ý: PortalContext phải có sẵn trong app của bạn
            string baseVirtual = $"!/Uploaded/CT{PortalContext.CurrentUser.CurrentCompanyId}/{PortalContext.Session.SessionType}/U{PortalContext.CurrentUser.User.UserId}/";
            string virtualPath = baseVirtual + cfg.FolderName + "/";

            // Map sang physical path
            string clean    = virtualPath.TrimStart('!', '/').Replace("/", "\\");
            string physical = HttpContext.Current.Server.MapPath("~/" + clean);

            // Ensure folder exists
            if (!Directory.Exists(physical))
            {
                Directory.CreateDirectory(physical);
            }

            return new ResourceInfo
            {
                VirtualPath       = virtualPath,
                PhysicalPath      = physical,
                AllowedExtensions = cfg.AllowedExtensions,
                MaxSize           = cfg.MaxSize
            };
        }

        // Bảo vệ path để tránh .. hoặc đường dẫn ngoài basePhysical
        public static string CombineSafe(string basePhysical, string relative)
        {
            if (string.IsNullOrEmpty(relative)) return basePhysical;
            // remove leading slashes
            relative = relative.TrimStart('/', '\\');
            // normalize any .. segments
            var combined = Path.GetFullPath(Path.Combine(basePhysical, relative));
            var baseFull = Path.GetFullPath(basePhysical);
            if (!combined.StartsWith(baseFull, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Invalid path");
            return combined;
        }

        public static bool IsAllowedExtension(string fileName, string[] allowed)
        {
            var ext = Path.GetExtension(fileName ?? "").TrimStart('.').ToLower();
            if (string.IsNullOrEmpty(ext) && allowed.Length == 0) return true;
            return allowed.Length == 0 || allowed.Contains(ext, StringComparer.OrdinalIgnoreCase);
        }
    }
}