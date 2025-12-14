using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;

namespace Core.Sites.Libraries.Utilities.Sites.Menus
{
    [ParseChildren(typeof(MenuItem), DefaultProperty = "Items")]
    [PersistChildren(true)]
    public class GroupMenu : MenuItemBase<GroupMenu>
    {
                     public string         Title   { set; get; }
                     public string         BgColor { set; get; }
                     public string         Icon    { set; get; }
        [JsonIgnore] public List<MenuItem> Items   { set; get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [JsonIgnore] public MenuTop        MenuTop { set; get; }
    }
}