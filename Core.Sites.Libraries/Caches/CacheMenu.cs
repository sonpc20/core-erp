using Core.Caching;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Web;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace Core.Sites.Libraries.Caches
{
    public class CacheMenu : CacheByWebCacheFactory<CacheMenu.Data, CacheMenu>
    {
        protected override Data LoadForCache()
        {
            var page = new Page { };
            var control = page.LoadControl("~/Web/Controls/Menus/Menus.ascx");
            page.Controls.Add(control);

            var iMenu = control as IMenu;

            var data = new Data { Menus = iMenu.Menus };
            data.Items = data.Menus.SelectMany(m => m.Groups.Select(g => { g.MenuTop = m; return g; }).SelectMany(g => g.Items.Select(mi => { mi.GroupMenu = g; return mi; })))
                .Join(PortalContext.PathItems, mi => mi.Module, pi => pi.Key, (mi,pi) => { mi.ModulePath = pi.Value; return mi; })
                .ToList();
            return data;
        }

        public class Data
        {
            public List<MenuTop>  Menus { set; get; }
            public List<MenuItem> Items { set; get; }

            public IEnumerable<MenuItem> LoadMenuOfPers(List<int> pers, SessionType sessionType) => Items
                .Where(mi => mi.GroupMenu.MenuTop.SessionType == SessionType.Unknown || mi.GroupMenu.MenuTop.SessionType == sessionType)
                .Where(mi => mi.ListPers.Join(pers, pm => pm, pu => pu, (pm, pu) => pu).Any());

            public IEnumerable<MenuItem> LoadMenuOfCurrentUser() => LoadMenuOfPers(PortalContext.Session.IAccountInfo.Pers(), PortalContext.Session.SessionType);
        }

        public interface IMenu
        {
            List<MenuTop> Menus { get; }
        }
    }
}
