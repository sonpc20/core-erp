using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.CompanyBranches
{
    [ManageModulePers(Add = Per.P_71, Edit = Per.P_72, Delete = Per.P_73)]
    public partial class ManageCompanyBranches : GridModule<CompanyBranch, CompanyBranch.Query>
    {

    }
}