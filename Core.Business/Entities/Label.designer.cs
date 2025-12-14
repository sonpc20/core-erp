using System.Collections.Generic;
namespace Core.Business.Entities
{
    public partial class Label
    {
        //public static List<LabelItem> GetAllLabelItems() => Inst.ExeStoreToList<LabelItem>(MainDbStore.sp_Languages_Labels_GetAll);
        public static IEnumerable<LabelItem> GetAllLabelItems(int companyId, int languageId) => Inst.ExeStoreCastToList<LabelItem>("sp_Languages_Labels_GetByLanguageId", companyId, languageId);

        public class LabelItem
        {
            public int    LanguageId { set; get; }
            public string Value      { set; get; }
            public string Lexicon    { set; get; }
            public bool   ForJs      { set; get; }

            public override string ToString() => $"{Lexicon}_{LanguageId}";
        }
    }
}
