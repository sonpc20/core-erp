using Core.Business.Entities;
using Core.Business.Entities.CRM;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.CRM.PartnerTypes
{
    [Js("/Web/Projects/CRM/PartnerTypes/ManagePartnerTypes.js")]
    [ManageModulePers(Add = Per.P_191, Edit = Per.P_192, Delete = Per.P_193)]
    public partial class ManagePartnerTypes : GridModule<PartnerType, PartnerType.Query>
    {

    }
}