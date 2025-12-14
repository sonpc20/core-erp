using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.CompanyPackageServices
{
    [ManageModulePers(Add = Per.P_131, Edit = Per.P_132, Delete = Per.P_133)]
    public partial class ManageCompanyPackageServices : GridModule<CompanyPackageService, CompanyPackageService.Query>
    {

    }
}