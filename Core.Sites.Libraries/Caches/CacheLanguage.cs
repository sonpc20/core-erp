using Core.Business.Entities;
using Core.Caching;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Caches
{
    public class CacheLanguage : CacheByWebCacheFactory<List<Language>, CacheLanguage>
    {
        protected override List<Language> LoadForCache() => Language.Inst.GetAllToList();
    }
}