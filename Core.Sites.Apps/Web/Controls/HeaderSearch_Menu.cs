using Core.Sites.Libraries.Caches;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Controls
{
    public class HeaderSearch_Menu : HeaderSearchSource<HeaderSearch_Menu.Item>
    {        
        protected override string Icon           => "bi bi-list";
        protected override string StartKeySearch => "menu";
        protected override string Label          => "Menu chức năng";
        protected override bool   CanSearch      => true;

        protected override IEnumerable<Item> DoSearchs(string keySearch) => CacheMenu.GetData().LoadMenuOfCurrentUser()
            .Where(m => m.Title.IndexOf(keySearch, StringComparison.OrdinalIgnoreCase) >= 0)
            .Select(m => new Item 
            {
                Title     = m.Title,
                Icon      = m.Icon,
                Url       = m.MenuUrl,
                Group     = m.GroupMenu.Title,
                GroupIcon = m.GroupMenu.Icon,
            });

        public class Item : HeaderSearchItem
        {
            public string Url { set; get; }
        }
    }
}