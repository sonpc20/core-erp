using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Web.Extensions;
using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using SMenuItem = Core.Sites.Libraries.Utilities.Sites.Menus.MenuItem;
namespace Core.Sites.Apps.Web.Controls
{
    public partial class MenuLeft : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CacheMenu.GetData().LoadMenuOfCurrentUser().GroupBy(m => m.GroupMenu.MenuTop).BindTo(rpMenuTop);
        }

        protected void RpMenuTop_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            e.As<IGrouping<MenuTop, SMenuItem>>().GroupBy(m => m.GroupMenu).BindTo(e.Find<ShRepeater>("rpGroup"));
        }

        protected void RpGroup_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            e.As<IGrouping<GroupMenu, SMenuItem>>().BindTo(e.Find<ShRepeater>("rpMenuItem"));
        }
    }
}