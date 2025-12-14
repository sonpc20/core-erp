using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.Acc
{
    public class FormulaBuilderDetailAccount : FormulaBuilderDetailAccount<FormulaBuilderDetailAccount>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.FormulaBuilders.Details.Accounts]") { Name = "Tài khoản trong công thức"; }
        }
    }

    [FormulaBuilderDetailAccount.Table]
    public class FormulaBuilderDetailAccount<TFormulaBuilderDetailAccount> : MainDb.Entity<TFormulaBuilderDetailAccount>, IModel<int> where TFormulaBuilderDetailAccount : FormulaBuilderDetailAccount<TFormulaBuilderDetailAccount>, new()
    {
        #region Properties
        [FieldIdentity]               public int Id                     { get; set; }
        [Field("Chi tiết công thức")] public int FormulaBuilderDetailId { get; set; }
        [Field("Tài khoản")]          public int AccountId              { get; set; }

        [JsonIgnore]                  public int Key { get => Id; set => Id = value; }
        #endregion
    }
}
