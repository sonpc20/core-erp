using Core.Attributes;
using Core.Extensions;
using System;
namespace Core.Caching
{
    public class CacheFactoryAttribute : ClassInfoAttribute
    {
        public Type TypeFactory { set; get; }
        public ICacheProvider GetCacheProvider() => TypeFactory.CreateInstance<ICacheFactory>().Provider;
    }
}
