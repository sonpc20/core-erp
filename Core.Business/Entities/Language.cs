using Core.DataBase.ADOProvider.Attributes;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    [TableInfo(MainDbTable.Languages, Name = "Ngôn ngữ")]
    public partial class Language : MainDb.Entity<Language>
    {
        #region properties
        [FieldIdentity] public int    LanguageId { set; get; }
        [Field]         public string Flag       { set; get; }
        [Field]         public string Name       { set; get; }
        [Field]         public int    Stt        { set; get; }
        [Field]         public string Icon       { set; get; }
        [Field]         public string Color      { set; get; }
        #endregion

        public static List<Language> GetLanguages() => Inst.ExeStoreToList("sp_Languages_GetData");

        public class Db : MainDb.Entity<Db> { }
    }
}