using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Acc
{
    public class AccountSummaryByMonth : AccountSummaryByMonth<AccountSummaryByMonth>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Summaries.ByMonths]") { }
        }
    }

    [AccountSummaryByMonth.Table]
    public class AccountSummaryByMonth<TAccountSummaryByMonth> : MainDb.Entity<TAccountSummaryByMonth> where TAccountSummaryByMonth : AccountSummaryByMonth<TAccountSummaryByMonth>, new()
    {
        #region Properties
        [FieldIdentity] public int      Id              { get; set; }
        [Field]         public int      CompanyBranchId { get; set; }
        [Field]         public int      Month           { get; set; }
        [Field]         public int      Year            { get; set; }
        [Field]         public int      MonthYear       { get; set; }
        [Field]         public int      AccountId       { get; set; }
                                       
        [Field]         public decimal? TotalMoney      { get; set; }
        [Field]         public decimal? TotalMoney_In   { get; set; }
        [Field]         public decimal? TotalMoney_Out  { get; set; }
        #endregion
    }
}