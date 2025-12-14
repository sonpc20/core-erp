using Core.Sites.Libraries.Helpers;
using Core.Web;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Business
{
    public class SiteAccountSession : SiteSession<AccountSession>
    {
        public override SessionType SessionType => SessionType.Account;
        public List<int> GetPermissionsCanAssignForCompany(int companyId) => CompanyHelper.GetPermissionOfCompany(companyId).Join(AccountInfo.Pers(), cp => cp.PermissionId, p => p, (cp, p) => p).ToList();
    }
}