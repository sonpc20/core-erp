using Spire.Doc.Fields.Shape;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace Core.Sites.Apps.FileManager
{
    public interface FileProviderBase
    {
        FileManagerResponse GetFiles(string path, bool showHiddenItems, params FileManagerDirectoryContent[] data);

        FileManagerResponse Create(string path, string name, params FileManagerDirectoryContent[] data);

        FileManagerResponse Details(string path, string[] names, params FileManagerDirectoryContent[] data);

        FileManagerResponse Delete(string path, string[] names, params FileManagerDirectoryContent[] data);

        FileManagerResponse Rename(string path, string name, string newName, bool replace = false, bool showFileExtension = true, params FileManagerDirectoryContent[] data);

        FileManagerResponse Copy(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data);

        FileManagerResponse Move(string path, string targetPath, string[] names, string[] renameFiles, FileManagerDirectoryContent targetData, params FileManagerDirectoryContent[] data);

        FileManagerResponse Search(string path, string searchString, bool showHiddenItems, bool caseSensitive, params FileManagerDirectoryContent[] data);

        // Đổi FileStreamResult -> FileStream cho WebForms
        FileStream Download(string path, string[] names, params FileManagerDirectoryContent[] data);

        // Dùng HttpPostedFileBase thay vì IFormFile
        FileManagerResponse Upload(string path, IList<HttpPostedFileBase> uploadFiles, string action, long size, params FileManagerDirectoryContent[] data);

        FileStream GetImage(string path, string id, bool allowCompress, ImageSize size, params FileManagerDirectoryContent[] data);
    }
}