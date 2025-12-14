using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.LoginLogs
{
    public partial class ManageLoginLogs : GridModuleBase<User.LoginLog, User.LoginLog.DataSource>
    {
        [SetData] public string Success { set; get; } = "Thành công".Translate();
        [SetData] public string Fail    { set; get; } = "Thất bại".Translate();
    }
}