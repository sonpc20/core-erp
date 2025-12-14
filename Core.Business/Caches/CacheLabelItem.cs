using Core.Business.Entities;
using Core.Caching;
using Core.Extensions;
using Core.Settings;
using Core.Web.WebBase;
using System.Collections.Generic;
namespace Core.Business.Caches
{
    public class CacheLabelItem : CacheByWebCacheFactory<Dictionary<string, LabelItemForCache>>
    {
        [PropertyCacheOptional("CompanyId")]  public int CompanyId  { set; get; }
        [PropertyCacheOptional("LanguageId")] public int LanguageId { set; get; }

        protected override Dictionary<string, LabelItemForCache> LoadForCache()
        {
            var data = new Dictionary<string, LabelItemForCache> { };
            Label.GetAllLabelItems(BackendSetting.CompanyFullPermission, LanguageId).ForEach(l => data[l.Lexicon] = new LabelItemForCache { Value = l.Value });
            if (CompanyId != 0 && CompanyId != BackendSetting.CompanyFullPermission) Label.GetAllLabelItems(CompanyId, LanguageId).ForEach(l => 
            {
                data.GetOrNew(l.Lexicon).Value = l.Value;
                // data[l.Lexicon].Value = l.Value;
            });

            return data;
        }
    }
}