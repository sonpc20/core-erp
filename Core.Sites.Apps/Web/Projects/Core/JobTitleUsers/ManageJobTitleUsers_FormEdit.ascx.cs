using Core.Business.Entities;
using Core.Sites.Libraries.Utilities.Sites;
using System;

namespace Core.Sites.Apps.Web.Projects.Core.JobTitleUsers
{
    public partial class ManageJobTitleUsers_FormEdit : FormEdit<JobTitleUser>
    {
        protected override void CreateNew(JobTitleUser t)
        {
            Entity.FromDate        = Stw.DateNow;
            Entity.CompanyBranchId = t.CompanyBranchId;
            Entity.DepartmentId    = t.DepartmentId;
            Entity.JobTitleId      = t.JobTitleId;
            Entity.UserId          = t.UserId;
            Entity.Month           = Entity.FromDate.Value.Month;
            Entity.Year            = Entity.FromDate.Value.Year;
        }

        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave<JobTitleUser> data)
        {
            data.Entity.FromDate  = new DateTime(data.Entity.Year, data.Entity.Month, 1);
            data.Entity.MonthYear = data.Entity.Year * 12 + data.Entity.Month;

            data.Entity.ThrowIfExists(f => f.JobTitleUserId, f => f.Month, f => f.Year, f => f.UserId);
        }
    }
}