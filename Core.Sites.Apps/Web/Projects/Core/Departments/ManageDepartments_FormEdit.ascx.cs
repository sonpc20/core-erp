using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.Departments
{
    public partial class ManageDepartments_FormEdit : FormEdit<Department>
    {
        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave<Department> data)
        {
            if (data.Old == null) return;
            if (data.Old.CompanyBranchId != data.Entity.CompanyBranchId) data.Entity.ThrownIfUsedWhenUpdate();
        }
    }
}