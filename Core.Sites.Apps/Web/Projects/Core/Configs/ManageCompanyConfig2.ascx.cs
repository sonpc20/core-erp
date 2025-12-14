using Core.Attributes;
using Core.Business.Entities;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.SControls;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase.HtmlBuilders;
using System.Reflection;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Js("/Web/Projects/Core/Configs/ManageCompanyConfig2.js")]
    public partial class ManageCompanyConfig2 : ManageConfigs<Company.Config.Item, ManageCompanyConfig2.Query>
    {
        public int Tab { set; get; }

        public class Query : ConfigQuery<Company.Config.Item>
        {
            protected override Company.Config.Item GetEntityConfig() => Company.Config.Inst.GetByCompanyId(CompanyId);
            protected override IHtml GetInput(PropertyInfo pi, ConfigItem ci)
            {
                return base.GetInput(pi, ci);
            }
            protected override string GetTab(ConfigItem ci) => ci.Tab == null ? string.Empty : ((Company.Config.Tab)ci.Tab).GetNameOf();
        }
        public class TabInput : SSelectEnum<Company.Config.Tab, TabInput> { }

        protected override void OnSaveConfig(int companyId, string key, string value, Company.Config.Item t)
        {
            var old = Company.Config.Inst.GetByCompanyId(companyId);

            //switch (key)
            //{
            //    // Tìm Id Account cho Bank bị xóa
            //    case nameof(Company.Config.Item.AccountIdForBank):
            //        old.AccountIdForBanks.FindNewItems(value.SplitTo<int>(), o => o, n => n).ToList().ForEach(oId => ValidateWhenRemoveAccountId(oId, ObjectType.AccountBank, companyId));
            //        value.SplitTo<int>().ForEach(aId => ValidateAccountId(aId));
            //        break;

            //    case nameof(Company.Config.Item.AccountIdForEmployee):
            //        ValidateWhenRemoveAccountId(old.AccountIdForEmployee, ObjectType.Employee, companyId);
            //        ValidateAccountId(Convert.ToInt32(value));
            //        break;

            //    case nameof(Company.Config.Item.BaseCurrencyId): ValidateBaseCurrencyId(companyId, Convert.ToInt32(value), old.BaseCurrencyId); break;
            //}

            new Company.Config { CompanyId = companyId, KeyConfig = key, Value = value }.UpdateConfig();

            new CacheCompanyConfig { CompanyId = companyId }.Clear();
            PortalContext.ApiToServer.ReloadConfigByCompany(companyId);
        }

        //private void ValidateBaseCurrencyId(int companyId, int newCurrencyId, int oldCurrencyId)
        //{
        //    if (oldCurrencyId == 0) return;
        //    var rates = new ExchangeRate.DataSource { CompanyId = companyId, Length = 1 }.GetList();
        //    if (rates.Count > 0) throw new Error(Const.ACC_M4);
        //    new Currency { CurrencyId = oldCurrencyId }.ThrownIfUsedWhenDelete();
        //}

        protected void WithGrid(SGrid<ConfigItem> grid)
        {
            grid.Button(btn => 
            {
                btn.Content   = "Khởi tạo dữ liệu ban đầu cho hệ thống";
                btn.IconCss   = "bi bi-files";
                btn.Click     = "showFormCopy";
                btn.IsPrimary = true;
            });
        }
    }
}