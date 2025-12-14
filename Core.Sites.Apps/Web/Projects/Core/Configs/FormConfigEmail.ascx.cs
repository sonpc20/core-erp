using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    [Js("/Web/Projects/Core/Configs/FormConfigEmail.js")]
    public partial class FormConfigEmail : FormConfigBase<Company.Config.Email>
    {
        public string TypeObject { set; get; }
    }
}