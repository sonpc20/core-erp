using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.ExchangeRates
{
    [ManageModulePers(Add = Per.P_151, Edit = Per.P_152, Delete = Per.P_153)]
    public partial class ManageExchangeRates : GridModule<ExchangeRate, ExchangeRate.Query>
    {

    }
}