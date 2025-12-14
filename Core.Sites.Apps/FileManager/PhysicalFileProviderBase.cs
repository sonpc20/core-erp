namespace Core.Sites.Apps.FileManager
{
    public interface PhysicalFileProviderBase : FileProviderBase
    {
        void RootFolder(string folderName);
    }
}