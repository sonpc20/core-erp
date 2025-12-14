using Core.Extensions;
using Core.Web.WebBase;
using System.Configuration;

namespace Core.Utility.Language
{
    public class LanguageHelper
    {
        private static IProviderLanguage CreateProviderLanguage()
        {
            try { return ConfigurationManager.AppSettings["LanguageHelper"].CreateInstance<IProviderLanguage>(); }
            catch { return new ProviderNoneLanguage(); }
        }

        private static readonly IProviderLanguage provider = CreateProviderLanguage();

        public static string GetLabel(string lexicon) => provider.GetLabel(lexicon);
        public static LabelItemForCache GetLabelItem(string lexicon) => provider.Get(lexicon);
    }
}