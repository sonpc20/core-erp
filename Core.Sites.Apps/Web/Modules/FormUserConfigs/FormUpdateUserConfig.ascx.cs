using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using System.Collections.Generic;
namespace Core.Sites.Apps.Web.Modules.FormUserConfigs
{
    [Script(Src = "/Web/Modules/FormUserConfigs/FormUpdateUserConfig.js")]
    [Module]
    public partial class FormUpdateUserConfig : FormEdit<UserConfig, FormUpdateUserConfig.ModuleProvider>
    {
        protected override UserConfig GetForEdit() => UserConfig.GetByUserIdWithDefault(PortalContext.CurrentUser.User.UserId);

        public class ModuleProvider : ManageModuleProvider<UserConfig, int>
        {
            protected override void Save(UserConfig t, List<LogEntity> logEntities, IDataBaseService service)
            {
                t.UserId = PortalContext.CurrentUser.User.UserId;
                base.Save(t, logEntities, service);
            }
        }
    }
}