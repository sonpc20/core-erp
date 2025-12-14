using Core.DataBase.ADOProvider.Attributes;

namespace Core.Business.Entities.Acc
{
    public class AccountSummaryInvoiceByMonth : AccountSummaryInvoiceByMonth<AccountSummaryInvoiceByMonth>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Summaries.Invoices.ByMonths]") { }
        }
    }

    [AccountSummaryInvoiceByMonth.Table]
    public class AccountSummaryInvoiceByMonth<TAccountSummaryInvoiceByMonth> : MainDb.Entity<TAccountSummaryInvoiceByMonth> where TAccountSummaryInvoiceByMonth : AccountSummaryInvoiceByMonth<TAccountSummaryInvoiceByMonth>, new()
    {
        #region Properties
        [FieldIdentity] public int      Id                           { get; set; }
        [Field]         public int      CompanyBranchId              { get; set; }
        [Field]         public int      Month                        { get; set; }
        [Field]         public int      Year                         { get; set; }
        [Field]         public int      MonthYear                    { get; set; }
        [Field]         public int      AccountId                    { get; set; }
        [Field]         public int      CurrencyId                   { get; set; }
                                                                     
        [Field]         public decimal? TotalMoneyIn                 { get; set; }
        [Field]         public decimal? TotalMoneyOut                { get; set; }
        [Field]         public decimal? TotalMoneyInExtend           { get; set; }
        [Field]         public decimal? TotalMoneyOutExtend          { get; set; }
                                                                     
        [Field]         public decimal? TotalMoneyIn_Exchange        { get; set; }
        [Field]         public decimal? TotalMoneyOut_Exchange       { get; set; }
        [Field]         public decimal? TotalMoneyInExtend_Exchange  { get; set; }
        [Field]         public decimal? TotalMoneyOutExtend_Exchange { get; set; }
        #endregion
    }
}