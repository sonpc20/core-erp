using Core.Business.Entities;
using Core.Sites.Libraries.SControls;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{    
    public partial class ManageGlobalConfigs_PageLoginConfig : FormConfigBase<GlobalConfig.PageLoginConfigInfo>
    {
        protected override string ModuleBase => "FormConfigBase";

        public class LoginFormInput : SSelectEnum<LoginForm, LoginFormInput> { }
    }
}