using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;

namespace Core.Sites.Apps.Web.Projects.Core.JobTitles
{
    public partial class ManageJobTitles_FormEdit : FormEdit<JobTitle>
    {
        protected override bool UseTransactionInSave => true;

        protected override void OnBeforeSave(DataSave<JobTitle> data)
        {
            if (data.Old == null) return;

            if (data.Old.CompanyBranchId != data.Entity.CompanyBranchId) data.Entity.ThrownIfUsedWhenUpdate();
            if (data.Old.DepartmentId    != data.Entity.DepartmentId   ) data.Entity.ThrownIfUsedWhenUpdate();
        }
    }
}