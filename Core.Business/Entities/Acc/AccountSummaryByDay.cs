using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities.Acc
{
    public class AccountSummaryByDay : AccountSummaryByDay<AccountSummaryByDay>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Summaries.ByDays]") { }
        }
    }

    [AccountSummaryByDay.Table]
    public class AccountSummaryByDay<TAccountSummaryByDay> : MainDb.Entity<TAccountSummaryByDay> where TAccountSummaryByDay : AccountSummaryByDay<TAccountSummaryByDay>, new()
    {
        #region Properties
        [FieldIdentity] public int       Id              { get; set; }
        [Field]         public int       CompanyBranchId { get; set; }
        [Field]         public DateTime? Date            { get; set; }
        [Field]         public int       AccountId       { get; set; }
                         
        [Field]         public decimal?  TotalMoney      { get; set; }
        [Field]         public decimal?  TotalMoney_In   { get; set; }
        [Field]         public decimal?  TotalMoney_Out  { get; set; }
        #endregion
    }
}
