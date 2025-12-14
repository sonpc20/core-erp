using Core.Business.Entities;
using Core.Sites.Apps.Web.Modules.Common;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using System.Collections.Generic;
using Core.Web;
using Core.Extensions;
using Core.Web.WebBase;
namespace Core.Sites.Apps.Web.Projects.Core.JobTitles
{
    [Js("/Web/Projects/Core/JobTitles/ManageJobTitles_Pers.js")]
    public partial class ManageJobTitles_Pers : FormAssignPermission
    {
        [SetData] public int              JobTitleId    { set; get; }
                  protected JobTitle      JobTitle      { set; get; }
                  protected Department    Department    { set; get; }
                  protected CompanyBranch CompanyBranch { set; get; }

        protected override void OnCreateForm(FormAssignPermissionControl form)
        {
            form.Title          = BuildEntity();
            form.Permissions    = JobTitlePermission.Get(JobTitleId);
            form.CanPermissions = (PortalContext.Session as SiteAccountSession).GetPermissionsCanAssignForCompany(JobTitle.CompanyId);
            form.SessionType    = SessionType.Account;
        }

        protected string BuildEntity()
        {
            JobTitle      = Get<JobTitle>     (JobTitleId);
            CompanyBranch = Get<CompanyBranch>(JobTitle.CompanyBranchId);
            Department    = Get<Department>   (JobTitle.DepartmentId);

            return "Phân quyền cho chức danh <span class='text-red ms-1'>{0}</span> thuộc <b class='ms-1'>{1}</b> của <b class='ms-1'>{2}</b>".Translate(JobTitle.JobTitleName, Department.DepartmentName, CompanyBranch.BranchName);
        }

        protected override void DoSave(List<int> pers)
        {
            JobTitleId = this.Query<int>("JobTitleId");
            BuildEntity();

            JobTitlePermission.Save(JobTitleId, pers);
            this.AlertActionOk(BuildEntity());
        }
    }
}