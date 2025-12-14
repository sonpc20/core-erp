using Core.Business.Entities.CRM;
using Core.Sites.Apps.Web.Projects.CRM.PartnerSources;
using Core.Sites.Libraries.SControls;

namespace Core.Sites.Apps.Web.Projects.CRM.Inputs
{
    public class PartnerSourceInput : SSelectInput<PartnerSource, PartnerSourceInput>.SourceForCompany<PartnerSource.Query>
    {
        protected override string Module => nameof(ManagePartnerSources);
    }
}