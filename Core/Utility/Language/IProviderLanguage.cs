using Core.Web.WebBase;

namespace Core.Utility.Language
{
    public interface IProviderLanguage
    {
        string GetLabel(string lexicon);
        LabelItemForCache Get(string lexicon);
    }

    public class ProviderNoneLanguage : IProviderLanguage
    {
        public LabelItemForCache Get(string lexicon) => null;
        public string GetLabel(string lexicon) => lexicon;
    }
}