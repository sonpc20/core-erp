using Core.Attributes;
using Core.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    public partial class Company
    {
        public partial class Config
        {
            public partial class Item
            {
                private AccountInfo accountInfo = null;
                [JsonIgnore] public AccountInfo AccountInfo
                {
                    get
                    {
                        if (accountInfo == null) accountInfo = AccountInfoJson.JsonToObject<AccountInfo>()?.Format() ?? new AccountInfo();
                        return accountInfo;
                    }
                }

                [ConfigAccount("Cấu hình tài khoản kế toán", Tab = Tab.Accounter)] public string AccountInfoJson { set; get; }
            }

            public class AccountInfo
            {
                [PropertyInfo("Loại tiền cơ bản")]               public int    BaseCurrencyId       { set; get; }
                [PropertyInfo("Tài khoản nhân viên")]            public int    AccountIdForEmployee { set; get; }
                [PropertyInfo("Tài khoản quỹ")]                  public string AccountIdForBank     { set; get; }
                [PropertyInfo("Tài khoản công nợ khách hàng")]   public int    AccountIdForCustomer { set; get; }
                [PropertyInfo("Tài khoản công nợ nhà cung cấp")] public int    AccountIdForSupplier { set; get; }

                [JsonIgnore] public int       AccountId_131 => AccountIdForCustomer;
                [JsonIgnore] public int       AccountId_331 => AccountIdForSupplier;

                [JsonIgnore] public List<int> AccountIdsObjectType { private set; get; } = new List<int> { };
                [JsonIgnore] public List<int> AccountIdForBanks    { private set; get; } = new List<int> { };

                public AccountInfo Format()
                {
                    if (AccountIdForBank.IsNotNull())
                    {
                        AccountIdForBanks   .AddRange(AccountIdForBank.SplitTo<int>());
                        AccountIdsObjectType.AddRange(AccountIdForBanks);
                    }

                    if (AccountIdForEmployee != 0) AccountIdsObjectType.Add(AccountIdForEmployee);
                    if (AccountIdForCustomer != 0) AccountIdsObjectType.Add(AccountIdForCustomer);
                    if (AccountIdForSupplier != 0) AccountIdsObjectType.Add(AccountIdForSupplier);

                    return this;
                }
            }
        }
    }
}