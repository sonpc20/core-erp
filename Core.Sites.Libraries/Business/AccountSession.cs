using Core.Business;
using Core.Business.Entities;
using Core.Sites.Libraries.Helpers;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Business
{
    public class AccountSession : MemberSession<User, User.UserSession, User.LoginLog>
    {
        protected override string Decrypt(string key)    => UserCookie.Decrypt(key);
        protected override string Encryt(string userIds) => UserCookie.Encryt(userIds);
        protected override List<int> GetPermissions()    => UserHelper.GetPermissions(User.UserId);
        protected override List<int> GetPersOfCompany()  => CompanyHelper.GetListPermissionOfCompany(User.CompanyId);
    }
}