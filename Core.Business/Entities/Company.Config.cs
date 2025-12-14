using Core.Attributes;
using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Reflectors;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Business.Entities
{
    public partial class Company
    {
        [TableInfo("[Companies.Configs]", Name = "Cấu hình Công ty")]
        public partial class Config : MainDb.Entity<Config>
        {
            #region Properties
            [FieldIdentity] public int    CompanyConfigId { set; get; }
            [Field]         public int    CompanyId       { set; get; }
            [Field]         public string KeyConfig       { set; get; }
            [Field]         public string Value           { set; get; }
            #endregion

            public class DataSource : Query<Config>
            {
                [Where.Equal] public string KeyConfig { set; get; }
                [Where.Equal] public string Value     { set; get; }
            }

            public Item              GetByCompanyId(int companyId) => GetConfigData(companyId).T1;
            public ConfigData        GetConfigData(int companyId)
            {
                var data = SelectToList(c => c.CompanyId == companyId);
                return new ConfigData { T3 = data, T1 = data.Parse(companyId), T2 = data.Count != 0 };
            }
            public static List<Item> Get() => Inst.GetAllCastToList().GroupBy(c => c.CompanyId).Select(g => g.ToList().Parse(g.Key)).ToList();

            public enum Tab : int
            {
                [FieldInfo("Tất cả", Default = true)] Unknown   = 0,
                [FieldInfo("Cấu hình email")]         Email     = 1,
                [FieldInfo("Cấu hình in")]            Printer   = 2,
                [FieldInfo("Kế toán")]                Accounter = 3,
                [FieldInfo("Tin nhắn")]               Sms       = 4,
                                                                
                [FieldInfo("Khác")]                   Other     = 100
            }
            public partial class Item : IConfig
            {
                [ConfigCompany(Name = "Công ty")] public int CompanyId { set; get; }

                public List<int> AccountIdsObjectType { private set; get; } = new List<int> { };
                public List<int> AccountIdForBanks    { private set; get; } = new List<int> { };

                public void Format()
                {
                    if (LogoWidth == 0) LogoWidth = 100;
                }
                public Item Copy()
                {
                    var item = new Item { };
                    var ps = ReflectTypeListPropertyWithAttribute<ConfigCanCopyAttribute>.Inst[item.GetType()];
                    ps.ForEach(p => p.T1.SetValue(item, p.T1.GetValue(this)));
                    return item;
                }
            }
            public class WebhookToken
            {
                [PropertyIndex(Index = 0)] public int    CompanyId { set; get; }
                [PropertyIndex(Index = 1)] public string Version   { set; get; } = "stway.vn";
            }

            public void UpdateConfig() => ExeStoreNoneQuery("sp_Companies_Configs_Update");
            public class ConfigCompanyAttribute : PropertyInfoAttribute { }
            public class ConfigCanCopyAttribute : Attribute             { }
            public class ConfigData : Pair<Item, bool, List<Config>>    { }
        }
    }

    public static class CompanyConfigExtension
    {
        public static Company.Config.Item Parse(this List<Company.Config> data, int companyId)
        {
            var values = data.ToDictionary(c => c.KeyConfig, c => (object)c.Value);
            var item = Model<Company.Config.Item>.Parse(values, false);
            item.CompanyId = companyId;
            item.Format();
            return item;
        }
    }
}