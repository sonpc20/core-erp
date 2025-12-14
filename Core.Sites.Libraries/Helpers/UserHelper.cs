using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Settings;
using Core.Sites.Libraries.Business;
using Core.Utility;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Libraries.Helpers
{
    public class UserHelper : IAjax
    {
        /// <summary>
        /// Lấy ra tập quyền của user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static List<int> GetPermissions(int userId)
        {
            // Nếu là quản trị tổng của tổng thì full quyền toàn hệ thống
            if (userId == BackendSetting.UserIdAdmin) return Per.List.Select(p => p.PermissionId).ToList();

            else
            {
                var user = new User { UserId = userId };
                user.GetByKey();

                // Nếu là admin của Công ty thì full quyền của Công ty
                var permissionOfCompanies = CompanyHelper.GetPermissionOfCompany(user.CompanyId);
                if (user.IsAdmin) return permissionOfCompanies.Select(pc => pc.PermissionId).ToList();

                // Còn lại thì quyền là tập con của quyền Công ty
                // var permissionOfUsers = UserPermission.Inst.GetPermissionOfUser2(userId);
                var permissionOfUsers = new JobTitleUser.QueryForPer { CompanyId = user.CompanyId, UserId = user.UserId }.Get().FirstOrDefault()?.PermissionIds ?? new List<int> { };
                return permissionOfUsers.Join(permissionOfCompanies, pu => pu, pc => pc.PermissionId, (pu, pc) => pu).Select(pu => pu).ToList();
            }
        }
        public static List<User> GetUsersHasPers(int companyId, params int[] permissions)
        {
            //var users = User.WithPermission.GetByWithPermissions(companyId);
            var ups = new JobTitleUser.QueryForPer { CompanyId = companyId }.Get();
            var permissionOfCompanies = CompanyHelper.GetPermissionOfCompany(companyId).Select(pc => pc.PermissionId).ToList();
            var uIds = ups.Where(user => 
            {
                if (user.IsAdmin) return permissionOfCompanies.Contains(permissions);
                return user.PermissionIds.Contains(permissions);
            }).Select(user => user.UserId).Distinct().ToList();

            if (uIds.Count == 0) return new List<User> { };
            return new User.Query { CompanyId = companyId, UserIds = uIds }.GetList();
        }

        /// <summary>
        /// Xem User hiện tại có thể cập nhật thông tin của UserId này hay không
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static Pair<bool, string> CanEditUserId(int userId, User user = null)
        {
            if (userId == 0 || PortalContext.CurrentUser.User.UserId == BackendSetting.UserIdAdmin) return new Pair<bool, string> { T1 = true };
            if (userId == PortalContext.CurrentUser.User.UserId && userId != BackendSetting.UserIdAdmin) return new Pair<bool, string> { T1 = false, T2 = "Bạn không thể cập nhật thông tin của chính mình" };

            if (user == null)
            {
                user = new User { UserId = userId };
                user.GetByKey();
            }

            PortalContext.CurrentUser.ThrowIfCompanyIdNotValidWithUserCurrent(user.CompanyId, string.Empty);

            //// có phải là Công ty con hay không
            //var isCompanyChild = new Company.Tree().FindChild(AccountInfo.User.CompanyId).Any(c => c.CompanyId == user.CompanyId);

            // Nếu là admin, nhưng bị tài khoản của Công ty cha sửa thì vẫn được.
            // if (user.IsAdmin && isCompanyChild && (AccountInfo.User.CompanyId != user.CompanyId)) return new Pair<bool, string> { T1 = false, T2 = "Bạn không thể cập nhật thông tin của quản trị" };
            if (user.IsAdmin && PortalContext.CurrentUser.User.CompanyId == user.CompanyId && user.CompanyId != BackendSetting.CompanyFullPermission) return new Pair<bool, string> { T1 = false, T2 = "Bạn không thể cập nhật thông tin của quản trị" };
            if (user.IsBoss  && PortalContext.CurrentUser.User.CompanyId == user.CompanyId && user.CompanyId != BackendSetting.CompanyFullPermission) return new Pair<bool, string> { T1 = false, T2 = "Bạn không thể cập nhật thông tin của Boss" };

            //// Nếu user cần sửa thuộc Công ty con của người đang sửa mới thực hiện được
            //if (!isCompanyChild)
            //    return new Pair<bool, string> { T1 = false, T2 = "Bạn không thể cập nhật tài khoản của Công ty khác" };

            return new Pair<bool, string> { T1 = true };
        }
                
        public static JobTitleUser.ItemOnlyId JobTitleOfUser(int userId) => new JobTitleUser.ItemOnlyId.Query { UserId = userId, Date = Stw.DateNow, FieldOrder = nameof(JobTitleUser.FromDate), Dir = Const.DESC }.GetFirst();
    }
}