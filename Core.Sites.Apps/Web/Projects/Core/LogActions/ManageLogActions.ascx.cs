using Core.Business.Entities.Log;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.LogActions
{
    [Js("/Web/Projects/Core/LogActions/ManageLogActions.js")]
    [Js("/Web/Projects/Core/LogActions/FormViewLogActionDetail.js")]
    public partial class ManageLogActions : GridModuleBase<Log, Log.DataSource>
    {

    }
}