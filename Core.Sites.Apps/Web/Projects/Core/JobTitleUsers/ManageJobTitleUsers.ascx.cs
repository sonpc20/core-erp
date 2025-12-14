using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.JobTitleUsers
{
    [Js("/Web/Projects/Core/JobTitleUsers/ManageJobTitleUsers.js")]
    [ManageModulePers(Add = Per.P_91, Edit = Per.P_92, Delete = Per.P_93)]
    public partial class ManageJobTitleUsers : GridModule<JobTitleUser, JobTitleUser.Query>
    {

    }
}