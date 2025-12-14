using Core.Business.Entities;
using Core.Settings;
using Core.Web;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Libraries.Helpers
{
    public class CompanyHelper
    {
        /// <summary>
        /// Lấy ra danh sách tập quyền của Công ty
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public static List<PerAttribute> GetPermissionOfCompany(int companyId)
        {
            // Công ty tổng thì full quyền
            if (companyId == BackendSetting.CompanyFullPermission) return Per.Get(SessionType.Account);

            // Ngược lại lấy theo dịch vụ mà Công ty đang dùng xem có tập quyền gì
            return Per.GetPermissionOfCompany(companyId);
        }

        public static List<int> GetListPermissionOfCompany(int companyId) => GetPermissionOfCompany(companyId).Select(p => p.PermissionId).ToList();
    }
}