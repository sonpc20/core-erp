using Core.Extensions;
using Core.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Libraries.Utilities.Sites
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public abstract class ResourceAttribute : Attribute
    {
        public static readonly string VerJs = Stw.DateNow.ToString("ddMMyyyyhhmmss");

        public ResourceAttribute(string src) => Src = src;

        private string src = string.Empty;
        public int Index { set; get; }
        public string Src
        {
            get => src;
            set
            {
                if (value.IsNotNull()) src = $"{value}?v={VerJs}";
                else src = string.Empty;
            }
        }

        [JsonIgnore] public override object TypeId => base.TypeId;
    }
    
    public class ReflectTypeListResourceAttribute : DictionaryCacheBase<Type, List<ResourceAttribute>, ReflectTypeListResourceAttribute>
    {
        protected override List<ResourceAttribute> GetValueForDic(Type key) => key.GetCustomAttributes(typeof(ResourceAttribute), true).Cast<ResourceAttribute>().OrderBy(s => s.Index).ToList();
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class JsAttribute : ResourceAttribute
    {
        public JsAttribute(string src) : base(src) { }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class CssAttribute : ResourceAttribute
    {
        public CssAttribute(string src) : base(src) { }
    }
}