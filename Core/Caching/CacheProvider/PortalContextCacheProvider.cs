using System.Collections.Generic;
using System.Web;
namespace Core.Caching.CacheProvider
{
    public class PortalContextCacheProvider : ICacheProvider
    {
        public void Set<T>(string key, T value, System.TimeSpan time) where T : class => HttpContext.Current.Items[key] = value;
        public T Get<T>(string key) where T : class => HttpContext.Current.Items[key] as T;
        public void Clear(List<string> patternKey) { }
        public void Clear(string key) => HttpContext.Current.Items[key] = null;
    }
}
