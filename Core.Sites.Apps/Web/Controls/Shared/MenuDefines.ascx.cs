using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Web.UI;

namespace Core.Sites.Apps.Web.Controls.Shared
{
    [ParseChildren(true)]
    public partial class MenuDefines : ControlBase, INamingContainer
    {
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)] public List<MenuTop> Menus { set; get; }
    }
}