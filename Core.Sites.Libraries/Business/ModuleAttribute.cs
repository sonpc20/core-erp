using Core.Attributes;
using Core.Extensions;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    public class ModuleAttribute : ClassInfoAttribute
    {
        public string Path        { set; get; }
        public string DefaultRoot { set; get; }

        public static implicit operator PathItem(ModuleAttribute m)
        {
            var paths = m.Type.FullName.Replace(m.AssemblyName, string.Empty).TrimStart('.').Split('.');

            return new PathItem
            {
                Name        = m.Type.Name,
                Path        = m.GetPath(paths),
                DefaultRoot = m.GetDefaultRoot(paths),
                Type        = m.Type
            };
        }

        protected virtual string GetPath       (string[] paths) => paths.Skip(2).Take(paths.Length - 3).JoinString(s => s, "/");
        protected virtual string GetDefaultRoot(string[] paths) => paths.Take(2).JoinString(s => s, "/");
    }
}