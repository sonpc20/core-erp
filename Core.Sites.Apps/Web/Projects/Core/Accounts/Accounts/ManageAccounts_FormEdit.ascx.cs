using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.Accounts
{
    public partial class ManageAccounts_FormEdit : FormEdit<Account>
    {
        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave<Account> data)
        {
            if (data.Entity.AccountId == 0 && data.Entity.ParentAccountId > 0)
            {
                ValidateUsedInConfig(data.Entity.ParentAccountId, data.Entity.CompanyId, null, Const.ACC_M5, data.Service);
                new Account { AccountId = data.Entity.ParentAccountId }.InService(data.Service).GetOneByKeyThrowIfNotExist().ThrownIfUsedWhenUpdate();
            }

            data.Entity.Code = data.Entity.Code.TrimMultipleWhiteSpace().ToUpper();
            data.Entity.Name = data.Entity.Name.TrimMultipleWhiteSpace().ToUpper();

            data.Entity.ThrowIfExists(c => c.AccountId, c => c.Code, c => c.CompanyId);
            new Account.Tree { CompanyId = data.Entity.CompanyId, Service = data.Service }.ThrownIfParentNotValid(data.Entity);

            if (data.Entity.AccountId != 0 && (data.Entity.ParentAccountId != data.Old.ParentAccountId || data.Entity.Code != data.Old.Code))
                data.Entity.ThrownIfUsedWhenUpdate(true);
        }

        public static void ValidateUsedInConfig(int accountId, int companyId, Account old, string msg, IDataBaseService service)
        {
            var config = Company.Config.New.InService(service).GetByCompanyId(companyId);
        }

        protected override void OnAfterSave(DataSave<Account> data)
        {
            Account.Db.New.InService(data.Service).UpdateMarkLastLevelOfAccount(data.Entity.AccountId);

            if (data.Old != null && data.Entity.Inverse != data.Old.Inverse)
                new Account.QueryInParent { AccountId = data.Old.AccountId }.Set(f => f.Inverse, data.Entity.Inverse).Exe(data.Service);
        }
    }
}