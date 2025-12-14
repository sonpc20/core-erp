using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using System.Collections.Generic;
using System.Web.UI;

namespace Core.Sites.Apps.Web.Controls.Menus
{
    public partial class Menus : UserControl, CacheMenu.IMenu
    {
        List<MenuTop> CacheMenu.IMenu.Menus => menuDefines.Menus;
    }
}