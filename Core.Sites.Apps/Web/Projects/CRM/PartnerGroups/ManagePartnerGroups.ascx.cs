using Core.Business.Entities;
using Core.Business.Entities.CRM;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.CRM.PartnerGroups
{
    [Js("/Web/Projects/CRM/PartnerGroups/ManagePartnerGroups.js")]
    [ManageModulePers(Add = Per.P_171, Edit = Per.P_172, Delete = Per.P_173)]
    public partial class ManagePartnerGroups : GridModule<PartnerGroup, PartnerGroup.Query>
    {

    }
}