using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Js("/Web/Projects/Core/Configs/ManageCompanyConfig2_AccountConfig.js")]
    public partial class ManageCompanyConfig2_AccountConfig : FormConfigBase<Company.Config.AccountInfo>
    {
        protected override bool NeedValidate => true;
        protected override void Validate(Company.Config.AccountInfo oldConfig, Company.Config.AccountInfo newConfig, Company.Config.Item config, int companyId)
        {
            oldConfig?.Format();
            newConfig?.Format();

            oldConfig?.AccountIdForBanks.FindNewItems(newConfig.AccountIdForBanks, o => o, n => n).ForEach(oId => ValidateWhenRemoveAccountId(oId, ObjectType.AccountBank, companyId));
            newConfig.AccountIdForBanks.ForEach(aId => ValidateAccountId(aId));

            if (oldConfig?.AccountIdForCustomer != newConfig.AccountIdForCustomer)
            {
                ValidateWhenRemoveAccountId(oldConfig?.AccountIdForCustomer ?? 0, ObjectType.Customer, companyId);
                ValidateAccountId(newConfig.AccountIdForCustomer);
            }

            if (oldConfig?.AccountIdForEmployee != newConfig.AccountIdForEmployee)
            {
                ValidateWhenRemoveAccountId(oldConfig?.AccountIdForEmployee ?? 0, ObjectType.Employee, companyId);
                ValidateAccountId(newConfig.AccountIdForEmployee);
            }

            if (oldConfig?.AccountIdForSupplier != newConfig.AccountIdForSupplier)
            {
                ValidateWhenRemoveAccountId(oldConfig?.AccountIdForSupplier ?? 0, ObjectType.Supplier, companyId);
                ValidateAccountId(newConfig.AccountIdForSupplier);
            }

            if (oldConfig?.BaseCurrencyId != newConfig.BaseCurrencyId)
                ValidateBaseCurrencyId(companyId, newConfig.BaseCurrencyId, oldConfig?.BaseCurrencyId ?? 0);
        }

        #region Validate tài khoản
        private void ValidateWhenRemoveAccountId(int accountId, ObjectType objectType, int companyId)
        {
            if (accountId == 0) return;
            ValidateWhenIfAccountIdUsed(accountId);
            if (new Account.Query { CompanyId = companyId, ObjectType = objectType }.Count() > 0) throw new Error(Const.ACC_M4);
        }
        private void ValidateWhenIfAccountIdUsed(int accountId)
        {
            if (accountId == 0) return;
            var account = new Account { AccountId = accountId };
            account.ThrownIfUsedWhenUpdate();
        }
        private void ValidateAccountId(int accountId)
        {
            if (accountId == 0) return;
            var account = new Account { AccountId = accountId };
            account.GetOneByKey();

            if (!account.MarkLastLevel) throw new Error(Const.ACC_M1, "Tài khoản".Translate());
            ValidateAccountLastLevel(accountId);
        }
        private void ValidateAccountLastLevel(int accountId)
        {
            var countByParentAccount = new Account.Query { ParentAccountId = accountId }.Count();
            if (countByParentAccount > 0) throw new Error(Const.ACC_M1, "Tài khoản".Translate());
        }
        #endregion

        private void ValidateBaseCurrencyId(int companyId, int newCurrencyId, int oldCurrencyId)
        {
            if (oldCurrencyId == 0) return;
            var rates = new ExchangeRate.Query { CompanyId = companyId, Length = 1 }.GetList();
            if (rates.Count > 0) throw new Error(Const.ACC_M4);
            new Currency { CurrencyId = oldCurrencyId }.ThrownIfUsedWhenDelete();
        }
    }
}