using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.PackageServices
{
    [Js("/Web/Projects/Core/PackageServices/ManagePackageServices.js")]
    [ManageModulePers(Add = Per.P_51, Edit = Per.P_52, Delete = Per.P_53)]
    public partial class ManagePackageServices : GridModule<PackageService, PackageService.QueryBase>
    {

    }
}