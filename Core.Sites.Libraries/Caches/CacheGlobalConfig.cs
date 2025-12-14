using Core.Api.Drivers.Server;
using Core.Business.Entities;
using Core.Caching;

namespace Core.Sites.Libraries.Caches
{
    public class CacheGlobalConfig : CacheByWebCacheFactory<CacheGlobalConfig.Data, CacheGlobalConfig>
    {
        protected override Data LoadForCache()
        {
            var config = GlobalConfig.Get() ?? GlobalConfig.Empty;
            var data = new Data { Config = config };
            data.ServerDriver = new ServerDriver { BaseUrl = data.Config.ServerApiBaseUrl };
            return data;
        }

        public class Data
        {
            public GlobalConfig Config { set; get; }
            public ServerDriver ServerDriver { internal set; get; }
        }
    }
}