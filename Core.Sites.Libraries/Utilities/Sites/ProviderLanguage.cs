using Core.Sites.Libraries.Business;
using Core.Utility.Language;
using Core.Web.WebBase;

namespace Core.Sites.Libraries.Utilities.Sites
{
    public class ProviderLanguage : IProviderLanguage
    {
        public LabelItemForCache Get(string lexicon) => PortalContext.GetLabelItem(lexicon);
        public string GetLabel(string lexicon) => PortalContext.GetLabel(lexicon);
    }
}