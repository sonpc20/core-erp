using Core.Business.Entities.CRM;
using Core.Sites.Apps.Web.Projects.CRM.PartnerTypes;
using Core.Sites.Libraries.SControls;

namespace Core.Sites.Apps.Web.Projects.CRM.Inputs
{
    public class PartnerTypeInput : SSelectInput<PartnerType, PartnerTypeInput>.SourceForCompany<PartnerType.Query>
    {
        protected override string Module => nameof(ManagePartnerTypes);
    }
}