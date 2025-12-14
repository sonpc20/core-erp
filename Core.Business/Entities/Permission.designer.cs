using Core.Web;
using System.Collections.Generic;
using System.Linq;
namespace Core.Business.Entities
{
    public partial class Per
    {
        public static List<PerAttribute> GetPermissionOfCompany(int companyId)
        {
            var psm = PackageServiceModule.GetByCompanyId(companyId);
            var pers = psm.SelectMany(psmi => UserPermission.ConvertToListPermission(psmi.PermissionIds)).Distinct();
            return pers.Join(Per.List, pId => pId, p => p.PermissionId, (pId, p) => p).ToList();
        }
        public static List<PerAttribute> Get(SessionType sessionType) => List.Where(pa => pa.SessionType == sessionType).ToList();
    }
}