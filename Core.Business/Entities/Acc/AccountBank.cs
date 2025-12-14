using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Newtonsoft.Json;

namespace Core.Business.Entities.Acc
{
    public class AccountBank : AccountBank<AccountBank>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Acc.Accounts.Banks]") { Name = "Tài khoản ngân hàng"; NeedValidateDelete = true; IconCss = "bi bi-bank"; }
        }

        public class Query : QueryBase.ForCompany, IQueryFilterOrgRequireBranch
        {
            [Where.Equal] public int  CompanyBranchId        { set; get; }
                          public bool RequireCompanyBranchId { set; get; }

            protected override bool Condition => this.Ok();
        }
    }

    [AccountBank.Table]
    public class AccountBank<TAccountBank> : MainDb.EntityFull<TAccountBank>, IModel<int>, IOrgEntityBranch, IEntityForLogShowName where TAccountBank : AccountBank<TAccountBank>, new()
    {
        #region Properties
        [FieldIdentity]                                            public int    AccountBankId    { get; set; }
        [Field("Chi nhánh")]                                       public int    CompanyBranchId  { get; set; }

        [FieldSearch("Mã tài khoản"), ValidatorLength(Max = 20)]   public string AccountBankCode  { get; set; }
        [FieldSearch("Tên tài khoản"), ValidatorLength(Max = 300)] public string AccountBankName  { get; set; }
        [Field("Ngân hàng"), ValidatorLength(Max = 500)]           public string BankName         { get; set; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]            public string Description      { get; set; }

        [Field("Tài khoản cha")]                                   public int    ParentAccountId  { get; set; }
        [Field("Kích hoạt")]                                       public bool   Activated        { get; set; }

        [JsonIgnore]                                               public int    Key              { get => AccountBankId; set => AccountBankId = value; }
        [JsonIgnore]                                               public string Name             => AccountBankName;
        #endregion
    }
}