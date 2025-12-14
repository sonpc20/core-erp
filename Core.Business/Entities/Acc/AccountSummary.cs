using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Acc
{
    public class AccountSummary : AccountSummary<AccountSummary>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Summaries]") { }
        }
    }

    [AccountSummary.Table]
    public class AccountSummary<TAccountSummary> : MainDb.Entity<TAccountSummary> where TAccountSummary : AccountSummary<TAccountSummary>, new()
    {
        #region Properties
        [FieldIdentity] public int      Id              { get; set; }
        [Field]         public int      AccountId       { get; set; }
        [Field]         public int      CompanyBranchId { get; set; }
        [Field]         public decimal? TotalMoney      { get; set; }
        #endregion
    }
}