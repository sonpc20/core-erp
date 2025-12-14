using Core.Sites.Libraries.SControls;
using Core.Sites.Libraries.Utilities.Sites;
using System;

namespace Core.Sites.Apps.Web.Projects.Core.Configs
{
    public partial class ManageConfigsControl : PortalModule<ConfigItem>
    {
        public ManageConfigsControl() => UseModuleTypeAction = false;
        public bool ShowTabName { set; get; } = true;
        public bool ShowUnit    { set; get; } = true;

        public event Action<SGrid<ConfigItem>> WithGrid;
        protected void OnGrid(SGrid<ConfigItem> grid) => WithGrid?.Invoke(grid);
    }
}