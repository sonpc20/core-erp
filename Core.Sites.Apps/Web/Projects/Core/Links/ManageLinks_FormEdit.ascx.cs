using Core.Business.Entities;
using Core.Settings;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Links
{
    public partial class ManageLinks_FormEdit : FormEdit<Link>
    {
        protected override void OnBeforeSave(DataSave<Link> data)
        {
            if (data.Entity.CompanyId != BackendSetting.CompanyFullPermission)            
                data.Entity.IsSystem = false;
        }
    }
}