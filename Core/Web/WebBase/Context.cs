using System;
using System.Web;
namespace Core.Web.WebBase
{
    public class Context
    {
        public static void Set<T>(string name, T data) { if (HttpContext.Current != null) HttpContext.Current.Items[name] = data; }
        public static T Get<T>(string name) //where T : class
        {
            if (HttpContext.Current == null) return default;
            var value = HttpContext.Current.Items[name];
            if (value == null) return default;
            return (T)value;
        }
        public static T Get<T>(string name, Func<T> func)
        {
            T t = Get<T>(name);
            if (t == null) Set(name, t = func());
            return t;
        }
    }
}