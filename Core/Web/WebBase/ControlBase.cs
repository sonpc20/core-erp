using Core.Extensions;
using Core.Utility;
using Core.Web.Extensions;
using System;
using System.Web;
using System.Web.UI;
using PageWeb = System.Web.UI.Page;
namespace Core.Web.WebBase
{
    public class ControlBase : UserControl
    {
        public virtual void InitData() { }

        public T GetParam<T>(string key, T @default = default) => CurrentContext.Request.Query(key, @default);
        public T GetParam<T>(string key)                       => CurrentContext.Request.Query(key, default(T));
        public int CreateRandomId()                            => Singleton<Random>.Inst.Next(99999);

        public HttpContext CurrentContext                      => HttpContext.Current;
        public string      Html                                => $"{this.GetHtml()}{ExtendHtml()}";
        public int         RandomId { private set; get; }      =  Singleton<Random>.Inst.Next(99999);
        
        public string      ControlName                         => BaseType.GetTypeName();
        public string      ModuleProject                       => BaseType.Assembly.FullName.Split(',')[0];

        protected virtual string ExtendHtml() => string.Empty;

        public static ControlBase DoLoad(Type type)
        {
            var page   = HttpContext.Current.CurrentHandler as PageWeb ?? new PageWeb();
            var cfa    = type.GetAttribute<ControlFolderAttribute>();
            var folder = cfa == null ? string.Empty : cfa.Folder;
            
            return folder.IsNull() 
                ? page.LoadControl("/{0}.ascx".Frmat(type.GetTypeName().Replace(".", "/").TrimStart('_'))) as ControlBase
                : page.LoadControl("/{0}/{1}.ascx".Frmat(folder, type.GetTypeName().Replace(".", "/").TrimStart('_'))) as ControlBase;
        }

        private Type baseType = null;
        protected Type BaseType
        {
            get
            {
                if (baseType == null) baseType = GetType().BaseType;
                return baseType;
            }
        }
    }

    /// <summary>
    /// Được dùng khi mà triển khai thêm project ngoài project chính đang thực hiện phát triển
    /// </summary>
    public class ControlFolderAttribute : Attribute
    {
        public string Folder { set; get; }
    }

    public class Control<T> where T : ControlBase
    {
        public static T Create() => ControlBase.DoLoad(typeof(T)) as T;
    }
}