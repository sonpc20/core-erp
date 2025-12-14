using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities.Acc
{
    public class AccountSummaryInvoiceByDay : AccountSummaryInvoiceByDay<AccountSummaryInvoiceByDay>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Summaries.Invoices.ByDays]") { }
        }
    }

    [AccountSummaryInvoiceByDay.Table]
    public class AccountSummaryInvoiceByDay<TAccountSummaryInvoiceByDay> : MainDb.Entity<TAccountSummaryInvoiceByDay> where TAccountSummaryInvoiceByDay : AccountSummaryInvoiceByDay<TAccountSummaryInvoiceByDay>, new()
    {
        #region Properties
        [FieldIdentity] public int       Id                           { get; set; }
        [Field]         public int       CompanyBranchId              { get; set; }
        [Field]         public DateTime? Date                         { get; set; }
        [Field]         public int       AccountId                    { get; set; }
        [Field]         public int       CurrencyId                   { get; set; }
                                                                      
        [Field]         public decimal?  TotalMoneyIn                 { get; set; }
        [Field]         public decimal?  TotalMoneyOut                { get; set; }
        [Field]         public decimal?  TotalMoneyInExtend           { get; set; }
        [Field]         public decimal?  TotalMoneyOutExtend          { get; set; }
                                                                      
        [Field]         public decimal?  TotalMoneyIn_Exchange        { get; set; }
        [Field]         public decimal?  TotalMoneyOut_Exchange       { get; set; }
        [Field]         public decimal?  TotalMoneyInExtend_Exchange  { get; set; }
        [Field]         public decimal?  TotalMoneyOutExtend_Exchange { get; set; }
        #endregion
    }
}