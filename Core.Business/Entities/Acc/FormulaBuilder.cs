using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.Acc
{
    public class FormulaBuilder : FormulaBuilder<FormulaBuilder>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.FormulaBuilders]") { Name = "Công thức kế toán"; NeedValidateDelete = true; IconCss = "bi bi-calculator"; }
        }
    }

    [FormulaBuilder.Table]
    public class FormulaBuilder<TFormulaBuilder> : MainDb.EntityFull<TFormulaBuilder>, IModel<int>, IEntityForLogShowName where TFormulaBuilder : FormulaBuilder<TFormulaBuilder>, new()
    {
        #region Properties
        [FieldIdentity]                                            public int    FormulaBuilderId { get; set; }
        [FieldSearch("Tên công thức"), ValidatorLength(Max = 300)] public string FormulaName      { get; set; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]            public string Description      { get; set; }
                                                                   
        [JsonIgnore]                                               public int    Key              { get => FormulaBuilderId; set => FormulaBuilderId = value; }
        [JsonIgnore]                                               public string Name             => FormulaName;
        #endregion
    }
}