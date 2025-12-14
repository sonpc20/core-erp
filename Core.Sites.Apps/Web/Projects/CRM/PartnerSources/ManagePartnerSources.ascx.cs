using Core.Business.Entities;
using Core.Business.Entities.CRM;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.CRM.PartnerSources
{
    [Js("/Web/Projects/CRM/PartnerSources/ManagePartnerSources.js")]
    [ManageModulePers(Add = Per.P_181, Edit = Per.P_182, Delete = Per.P_183)]
    public partial class ManagePartnerSources : GridModule<PartnerSource, PartnerSource.Query>
    {

    }
}