using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using System.Linq;
namespace Core.Sites.Apps.Web.Projects.Core.CompanyPackageServices
{
    [Js("/Web/Projects/Core/CompanyPackageServices/ManageCompanyPackageServices_FormEdit.js")]
    public partial class ManageCompanyPackageServices_FormEdit : FormEdit<CompanyPackageService>
    {
        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave<CompanyPackageService> data)
        {
            if (data.Entity.Id          == 0) data.Entity.StartTime   = Stw.DateNow;
            if (data.Entity.UserUpdated == 0) data.Entity.UserUpdated = PortalContext.CurrentUser.User.UserId;
                                              data.Entity.TimeUpdated = Stw.DateNow;
        }
        protected override void OnAfterSave(DataSave<CompanyPackageService> data)
        {
            var ps = data.Entity.PackageServiceIds.SplitTo<int>();

            if (data.Old == null) ps.ForEach(p => new CompanyPackageServiceDetail { PackageServiceId = p, CompanyPackageServiceId = data.Entity.Id }.InService(data.Service).Insert());

            else
            {                
                var olds = new CompanyPackageServiceDetail.Query { CompanyPackageServiceId = data.Entity.Id, Service = data.Service }.GetList();
                olds.FindNewItems(ps, o => o.PackageServiceId, p => p).ToList().ForEach(o => o.InService(data.Service).Delete());
                ps.FindNewItems(olds, p => p, o => o.PackageServiceId).ToList().ForEach(p => new CompanyPackageServiceDetail { PackageServiceId = p, CompanyPackageServiceId = data.Entity.Id }.InService(data.Service).Insert());
            }

            PortalContext.ApiToServer.ReloadPermisionsOfCompany(data.Entity.CompanyId);
        }

        protected override void CreateNew(CompanyPackageService t) => t.ApplyConfigToCompany = true;
    }
}