using Core.Business.Entities.CRM;
using Core.Sites.Apps.Web.Projects.CRM.PartnerGroups;
using Core.Sites.Libraries.SControls;

namespace Core.Sites.Apps.Web.Projects.CRM.Inputs
{
    public class PartnerGroupInput : SSelectInput<PartnerGroup, PartnerGroupInput>.SourceForCompany<PartnerGroup.Query>
    {
        protected override string Module => nameof(ManagePartnerGroups);
    }
}