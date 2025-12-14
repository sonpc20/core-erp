using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.Acc
{
    public class FormulaBuilderDetail : FormulaBuilderDetail<FormulaBuilderDetail>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.FormulaBuilders.Details]") { Name = "Chi tiết công thức"; IconCss = "bi bi-list-check"; }
        }
    }

    [FormulaBuilderDetail.Table]
    public class FormulaBuilderDetail<TFormulaBuilderDetail> : MainDb.EntityAuthor<TFormulaBuilderDetail>, IModel<int>, IEntityForLogShowName where TFormulaBuilderDetail : FormulaBuilderDetail<TFormulaBuilderDetail>, new()
    {
        #region Properties
        [FieldIdentity]                                          public int    FormulaBuilderDetailId { get; set; }
        [Field("Công thức")]                                     public int    FormulaBuilderId       { get; set; }
        [Field("STT")]                                           public int    Stt                    { get; set; }

        [FieldSearch("Tên báo cáo"), ValidatorLength(Max = 300)] public string ReportName             { get; set; }
        [Field("Ghi chú"), ValidatorLength(Max = 500)]           public string Description            { get; set; }

        [Field("Công thức tính"), ValidatorLength(Max = 1000)]   public string Formula                { get; set; }
        [Field]                                                  public int    Version                { set; get; }

        [JsonIgnore]                                             public int    Key                    { get => FormulaBuilderDetailId; set => FormulaBuilderDetailId = value; }
        [JsonIgnore]                                             public string Name                   => ReportName;
        #endregion
    }
}