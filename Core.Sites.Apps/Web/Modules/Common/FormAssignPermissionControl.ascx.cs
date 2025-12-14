using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Apps.Web.Controls;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Web;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Apps.Web.Modules.Common
{
    public partial class FormAssignPermissionControl : PortalModule<Empty>
    {
        public FormAssignPermissionControl() => UseModuleTypeAction = false;

                  public List<int>             Permissions       {         set; get; } // Tập quyền đã được gán
                  public List<int>             CanPermissions    {         set; get; }
                  public SessionType           SessionType       {         set; get; }
        [SetData] public string                Title             {         set; get; }
                  public List<PerAttribute>    SystemPermissions { private set; get; }

        protected override void OnInitData()
        {
            SystemPermissions = CanPermissions == null ?
                PortalContext.PermissionOfSystems(SessionType) :
                PortalContext.PermissionOfSystems(SessionType).Join(CanPermissions, pos => pos.PermissionId, cp => cp, (pos, cp) => pos).ToList();

            var menuOfPers = CacheMenu.GetData().LoadMenuOfPers(CanPermissions, SessionType).Where(mi => !mi.HideAssign).GroupBy(m => m.GroupMenu.MenuTop);
            if (Permissions == null) Permissions = new List<int>();

            accordions.Items = menuOfPers.Select(mt =>
            {
                var mtp = new MenuTopPers
                {
                    MenuTop = mt.Key,
                    MenuItems = mt.Select(mi =>
                    {
                        var mip = new MenuItemPers
                        {
                            MenuItem = mi,
                            Pers = mi.ListPers ?? new List<int> { },
                            Pers2 = mi.Pers.SplitTo<int>()
                        };

                        if (!mi.ListPersExcludeAssign.ListEmpty())
                        {
                            mip.Pers = mip.Pers.FindNewItems(mi.ListPersExcludeAssign, p => p, pig => pig).ToList();
                            mip.Pers2 = mip.Pers2.FindNewItems(mi.ListPersExcludeAssign, p => p, pig => pig).ToList();
                        }

                        return mip;
                    }).Where(mi => mi.Pers.Count + mi.Pers2.Count > 0).ToList()
                };

                return mtp;
            })
                .Where(mtp => mtp.MenuItems.Count > 0)
                .Select((mtp, index) => 
                {
                    var controlMenuTop     = Control<FormAssignPermissionByMenuTop>.Create();
                    var accordion          = new Accordion { Header = mtp.MenuTop.Title, IconCss = mtp.MenuTop.Icon, Control = controlMenuTop, Expanded = index == 0 };
                    controlMenuTop.MenuTop = mtp;
                    controlMenuTop.Main    = this;

                    return accordion;
                }).ToList();
        }

        public class MenuTopPers
        {
            public MenuTop            MenuTop   { set; get; }
            public List<MenuItemPers> MenuItems { set; get; }
        }

        public class MenuItemPers
        {
            public MenuItem  MenuItem { set; get; }
            public List<int> Pers     { set; get; }
            public List<int> Pers2    { set; get; }
        }
    }
}