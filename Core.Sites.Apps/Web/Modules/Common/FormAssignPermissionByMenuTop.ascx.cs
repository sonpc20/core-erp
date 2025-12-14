using Core.Extensions;
using Core.Sites.Apps.Web.Controls;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Web.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using static Core.Sites.Apps.Web.Modules.Common.FormAssignPermissionControl;
namespace Core.Sites.Apps.Web.Modules.Common
{
    public partial class FormAssignPermissionByMenuTop : PortalModule<Empty>
    {
        public FormAssignPermissionByMenuTop() => UseModuleTypeAction = false;

        public MenuTopPers                 MenuTop              { set; get; }
        public FormAssignPermissionControl Main                 { set; get; }
        private List<MenuItemPers>         CurrentBindMenuItems { set; get; }

        protected override void OnInitData() => rpMenuGroups.DoBind(MenuTop.MenuItems.GroupBy(m => m.MenuItem.GroupMenu));
        protected void RpMenuGroups_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            CurrentBindMenuItems = e.As<IGrouping<GroupMenu, MenuItemPers>>().ToList();
            e.Find<ShRepeater>("rpMenuItems").DoBind(CurrentBindMenuItems);
        }

        protected void RpMenuItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var rowCols    = e.Find<RowCols>("rowCols");
            rowCols.Data   = e.As<MenuItemPers>();
            rowCols.RowCss = e.Item.ItemIndex < CurrentBindMenuItems.Count - 1 ? "mt-2 mb-1 border-1 border-bottom border-gray row-menu-item" : "row-menu-item";
            rowCols.InitData();
        }

        protected void ColTitle_Bound(FCol col, object data)
        {
            var menuItem = data.As<MenuItemPers>();
            col.ContentOfContainer.Find<Literal>("ltrTitle").Text = $"<span data-cmd='toogleChecked'><i class='{menuItem.MenuItem.Icon}'></i> {menuItem.MenuItem.Title}</span>";
        }

        protected void ColPers_Bound(FCol col, object data)
        {
            var ltrPers  = col.ContentOfContainer.Find<Literal>("ltrPers");
            var menuItem = data.As<MenuItemPers>();

            var jform = JForm;
            menuItem.Pers .SJoin(Main.SystemPermissions, p => p, sp => sp.PermissionId, (p, sp) => jform.Checkbox($"P_{p}", 100, input: ip => ip.Options(op => op.Label(sp.Name).Checked(Main.Permissions.Contains(p)))));
            menuItem.Pers2.SJoin(Main.SystemPermissions, p => p, sp => sp.PermissionId, (p, sp) => jform.Checkbox($"P_{p}", 100, input: ip => ip.Options(op => op.Label(sp.Name).Checked(Main.Permissions.Contains(p)))));

            ltrPers.Text = jform.ToString();
        }
    }
}