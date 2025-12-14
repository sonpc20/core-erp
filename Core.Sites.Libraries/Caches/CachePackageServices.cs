using Core.Business.Entities;
using Core.Caching;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Caches
{
    public class CachePackageServices : CacheByWebCacheFactory<List<PackageService>>
    {
        protected override List<PackageService> LoadForCache() => PackageService.Inst.GetAllToList();
    }
}