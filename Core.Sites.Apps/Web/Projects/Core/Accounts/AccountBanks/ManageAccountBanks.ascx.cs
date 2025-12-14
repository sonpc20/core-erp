using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.AccountBanks
{
    [ManageModulePers(Add = Per.P_211, Edit = Per.P_212, Delete = Per.P_213)]
    public partial class ManageAccountBanks : GridModule<AccountBank, AccountBank.Query>
    {

    }
}