using Core.Business;
using Core.Business.Caches;
using Core.Business.Entities;
using Core.Extensions;
using Core.Settings;
using Core.Web.WebBase;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Business
{
    public class LabelContext
    {
        public int CompanyId { set; get; }
        public int LanguageId { set; get; }

        private Dictionary<string, LabelItemForCache> cacheLabelItem = null;
        public Dictionary<string, LabelItemForCache> CacheLabelItem
        {
            get
            {
                if (cacheLabelItem == null)
                    cacheLabelItem = new CacheLabelItem { CompanyId = CompanyId == 0 ? BackendSetting.CompanyFullPermission : CompanyId, LanguageId = LanguageId == 0 ? BackendSetting.Language : LanguageId }.Get();
                return cacheLabelItem;
            }
        }

        public Dictionary<string, Label.QueueItem> New { private set; get; } = new Dictionary<string, Label.QueueItem> { };
        public LabelItemForCache Get(string lexicon, bool requireLabel = false)
        {
            if (lexicon.IsNull()) return null;

            if (CacheLabelItem.TryGetValue(lexicon, out LabelItemForCache value))
            {
                if (value != null)
                {
                    if (value.Label == null && requireLabel) value.Label = Const.Data.TryGet(lexicon);
                    if (value.Label != null) return value;
                }
            }

            var labelAttr = Const.Data.TryGet(lexicon);
            var valueForDb = labelAttr != null ? labelAttr.Value : lexicon;

            value = new LabelItemForCache { Label = labelAttr, Value = valueForDb };
            CacheLabelItem[lexicon] = value;

            // Đồng thời lưu trữ gửi sang hàng đợi
            New[lexicon] = new Label.QueueItem { Lexicon = lexicon, Value = valueForDb, ForJs = false };

            return value;
        }
    }
}
