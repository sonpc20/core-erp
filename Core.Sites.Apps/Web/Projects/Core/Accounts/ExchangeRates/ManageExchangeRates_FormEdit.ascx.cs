using Core.Business.Entities.Acc;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.ExchangeRates
{
    public partial class ManageExchangeRates_FormEdit : FormEdit<ExchangeRate>
    {
        protected override void OnBeforeSave(DataSave<ExchangeRate> data)
        {
            data.Entity.ThrowIfExists(c => c.ExchangeRateId, c => c.CurrencyId, c => c.CompanyId);
        }
    }
}