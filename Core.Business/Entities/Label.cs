using Core.Attributes;
using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    [TableInfo(TableName = MainDbTable.Languages_Labels)]
    public partial class Label : MainDb.Entity<Label>, IModel<int>, ICommonSystem, IEntityForLogShowName, IVersion
    {
        #region properties
        [FieldIdentity]                             public int       LabelId     { set; get; }
        [Field(Name = "Từ vựng"), ValidatorRequire] public string    Lexicon     { set; get; }
        [Field(Name = "Mô tả")]                     public string    Description { set; get; }
        [Field(Name = "Trình duyệt")]               public bool      ForJs       { set; get; }
        [Field(Name = "Công ty")]                   public int       CompanyId   { set; get; }
        [Field(Name = "Hệ thống")]                  public bool      IsSystem    { set; get; }
        [Field(Name = "Ngày tạo")]                  public DateTime? CreatedDate { get; set; }
        #endregion

        public int Key
        {
            get => LabelId;
            set => LabelId = value;
        }

        [PropertyInfo(Name = "Dịch")] public string Value           { set; get; }
        [PropertyInfo(Name = "Stt")]  public int    Row             { get; set; }
                                      public int    LabelLanguageId { set; get; }

                                      public int    LabelId_2       { set; get; }
                                      public string Description_2   { set; get; }
                                      public string Value_2         { set; get; }

        public bool CheckExistedLexicon(int labelId, int companyId, string lexicon) => SelectFirstValue<int>("sp_Languages_Labels_CheckExistsLexicon", labelId, companyId, lexicon) != 0;
        public static Label GetByLexicon(int companyId, string lexicon) => Inst.ExeStoreToFirst("sp_Languages_Labels_GetByLexicon", lexicon, companyId);
        public static void UpdateForJs(int labelId, bool forJs) => Inst.ExeStoreNoneQuery("sp_Languages_Labels_UpdateForJs", labelId, forJs);

        [JsonIgnore] public string Name => Lexicon;
        [Field] public int Version { set; get; }

        public class DataSource : QueryBase<Label>.Module, ICompanyNeedDefault
        {
            public string Lexicon    { set; get; }
            public int    LanguageId { set; get; }
            public int    CompanyId  { set; get; }

            protected override List<Label> GetEntities() => Inst.ExeStoreToList<Label>(MainDbStore.sp_Languages_Labels_GetData, CompanyId, Lexicon, LanguageId, Start, Length, FieldOrder, Dir);
            protected override int         GetTotal()    => Inst.SelectFirstValue<int>(MainDbStore.sp_Languages_Labels_GetData_Count, CompanyId, Lexicon, LanguageId);

            protected override void OnAfterGet(List<Label> data)
            {
                data.ForEach(item => 
                {
                    if (item.LabelId_2 == 0) return;
                    item.LabelId     = item.LabelId_2;     item.LabelId_2     = 0;
                    item.Description = item.Description_2; item.Description_2 = null;
                    item.Value       = item.Value_2;       item.Value_2       = null;
                });
            }
        }

        public class QueueItem
        {
            public string Lexicon { set; get; }
            public string Value   { set; get; }
            public bool   ForJs   { set; get; }
        }
    }

    [TableInfo(MainDbTable.Languages_LabelLanguages)]
    public class LabelLanguage : MainDb.Entity<LabelLanguage>, IModel<int>, ILanguage<LabelLanguage, int, int>
    {
        #region properties
        [FieldIdentity]                       public int    LabelLanguageId { set; get; }
        [Field]                               public int    LabelId         { set; get; }
        [Field("Giá trị")] [ValidatorRequire] public string Value           { set; get; }
        [Field]                               public int    LanguageId      { set; get; }
        #endregion
        public int Key
        {
            get => LabelId;
            set => LabelId = value;
        }
        public List<LabelLanguage> GetEntityLanguages(int key) => SelectToList(ll => ll.LabelId == key);
        public int KeyLanguage
        {
            set => LabelLanguageId = value;
            get => LabelLanguageId;
        }
        public static void UpdateValue(int labelLanguageId, string value) => Inst.ExeStoreNoneQuery("sp_Languages_LabelLanguages_UpdateValue", labelLanguageId, value);
    }
}