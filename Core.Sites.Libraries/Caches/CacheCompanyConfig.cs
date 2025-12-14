using Core.Business.Entities;
using Core.Caching;
using Core.Sites.Libraries.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Caches
{
    public class CacheCompanyConfig : CacheByWebCacheFactory<CacheCompanyConfig.Data>
    {
        [PropertyCacheOptional("CompanyId")] public int CompanyId { set; get; }
        protected override Data LoadForCache() => new Data 
        {
            OfCompany = Company.Config.Inst.GetByCompanyId(CompanyId),
            Pers      = CompanyHelper.GetListPermissionOfCompany(CompanyId),
        };
        public class Data
        {
            public Company.Config.Item OfCompany { set; get; }
            public List<int>           Pers      { set; get; }
            public bool HasPers(params int[] pers) => Pers.Join(pers, pc => pc, p => p, (pc, p) => true).Any();
        }
    }
}