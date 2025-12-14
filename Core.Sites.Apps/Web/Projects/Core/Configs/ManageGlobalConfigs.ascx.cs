using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    public partial class ManageGlobalConfigs : ManageConfigs<GlobalConfig, ManageGlobalConfigs.Query>
    {
        protected override void OnSaveConfig(int companyId, string key, string value, GlobalConfig t)
        {
            var old = PortalContext.GlobalConfig.Config;

            var propertyType = t.GetType().GetProperty(key).PropertyType;
            var sValue = value.To(propertyType);
            old.SetValueToProperty(key, sValue);
            old.Update(key);

            new CacheGlobalConfig { }.Clear();
            PortalContext.ApiToServer.UpdateGlobalConfig(t);
        }

        public class Query : ConfigQuery<GlobalConfig>
        {
            protected override GlobalConfig GetEntityConfig() => GlobalConfig.Get();
        }

        protected override string ModuleBase => "ManageConfigs";
    }
}