using System.Collections.Generic;
using System.Web;

namespace Core.Sites.Apps.FileManager
{
    public class FileManagerParams
    {
        public string Name { get; set; }

        public string[] Names { get; set; }

        public string Path { get; set; }

        public string TargetPath { get; set; }

        public string NewName { get; set; }

        public object Date { get; set; }

        // Dùng cho WebForms
        public IEnumerable<HttpPostedFile> FileUpload { get; set; }

        public string[] ReplacedItemNames { get; set; }
    }
}