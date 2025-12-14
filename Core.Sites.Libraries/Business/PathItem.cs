using Core.Extensions;
using System;
namespace Core.Sites.Libraries.Business
{
    public class PathItem
    {
        public string Name        { set; get; }
        public string Path        { set; get; }
        public string DefaultRoot { set; get; }        
        public string Icon        { set; get; }
        public Type   Type        { set; get; }

        public string  GetPathControl  () => "~/{0}/{1}/{2}.ascx".Frmat(BuildPathRoot(), Path, Name);
        private string BuildPathRoot   () => DefaultRoot.IsNull() ? "Web/Modules" : DefaultRoot;
    }
}