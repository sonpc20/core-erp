using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Apps.Web.Modules.Common;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Apps.Web.Projects.Core.PackageServices
{
    [Js("/Web/Projects/Core/PackageServices/ManagePackageServices_Pers.js")]
    public partial class ManagePackageServices_Pers : FormAssignPermission
    {
        [SetData] public int PackageServiceId { set; get; }

        protected override void OnCreateForm(FormAssignPermissionControl form)
        {            
            form.Title          = "Phân quyền cho gói dịch vụ <span class='text-red ms-1'>{0}</span>".Translate(Get<PackageService>(PackageServiceId).Name);
            form.SessionType    = SessionType.Account;
            form.Permissions    = PackageServiceModule.GetPermissions(PackageServiceId);
            form.CanPermissions = PortalContext.PermissionOfSystems(SessionType.Account).Select(p => p.PermissionId).ToList();
        }

        protected override void DoSave(List<int> pers)
        {
            PackageServiceId = this.Query<int>("PackageServiceId");
            if (PackageServiceId == 0) throw new Error(Const.CORE_5);

            PackageServiceModule.Save(PackageServiceId, pers);

            if (this.Query<bool>("AssignForBoss"))
            {
                new CompanyPackageService.DataSource { FieldOrder = nameof(CompanyPackageService.CompanyName), PackageServiceId = PackageServiceId }.GetList().Where(c => c.EndTime == null || c.EndTime >= DateTime.Today).ForEach(c =>
                {
                    PortalContext.ApiToServer.ReloadPermisionsOfCompany(c.CompanyId);

                    var userBoss = User.Inst.SelectToList(u => u.CompanyId == c.CompanyId);
                    userBoss.Where(u => u.IsBoss).ForEach(u =>
                    {
                        var permissionOfUsers = UserPermission.Inst.GetPermissionOfUser2(u.UserId);
                        permissionOfUsers.AddRange(pers.FindNewItems(permissionOfUsers, p => p, p => p).ToList());
                        permissionOfUsers = permissionOfUsers.Distinct().ToList();

                        UserPermission.DoSave(u.UserId, permissionOfUsers);
                        PortalContext.ApiToServer.ReloadPermissionOfUser(c.CompanyId, u.UserId);
                    });
                });
            }

            this.AlertActionOk("Phân quyền cho gói {0}".Translate(new PackageService { PackageServiceId = PackageServiceId }.GetOneByKey().Name));
        }
    }
}