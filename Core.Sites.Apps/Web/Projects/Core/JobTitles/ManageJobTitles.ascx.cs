using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.JobTitles
{
    [Js("/Web/Projects/Core/JobTitles/ManageJobTitles.js")]
    [ManageModulePers(Add = Per.P_81, Edit = Per.P_82, Delete = Per.P_83)]
    public partial class ManageJobTitles : GridModule<JobTitle, JobTitle.Query>
    {

    }
}