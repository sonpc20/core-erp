using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Departments
{
    [ManageModulePers(Add = Per.P_61, Edit = Per.P_62, Delete = Per.P_63)]
    public partial class ManageDepartments : GridModule<Department, Department.Query>
    {

    }
}