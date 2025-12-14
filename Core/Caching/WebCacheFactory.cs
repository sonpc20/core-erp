using Core.Caching.CacheProvider;
using Core.Utility;
namespace Core.Caching
{
    public class WebCacheFactory : ICacheFactory
    {
        public ICacheProvider Provider => Singleton<WebCacheProvider>.Inst;
    }
}
