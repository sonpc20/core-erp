using Core.Business.Services;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    public partial class User
    {   
        public int GetTotalUserActive(int companyId)    => SelectFirstValue<int>("sp_Users_GetTotalUserActive", companyId);
        public int GetTotalUserByCompany(int companyId) => SelectFirstValue<int>("sp_Users_GetTotalUserActive_2", companyId);
        
        public bool IsExistedUsername(int userId, int companyId, string username) => SelectFirstValue<int>("sp_Users_CheckingExistsUserName", userId, companyId, username) != 0;
        public bool IsCompanyHasUserAdmin(int userId, int companyId)              => SelectFirstValue<int>("sp_Users_CheckCompanyHasUserAdmin", companyId, userId) != 0;

        public partial class Db : MainDb.Entity<Db>
        {
            public static int GetDataCountInCompany(int companyId)      => Inst.SelectFirstValue<int>("sp_Users_GetDataCountInCompany", companyId);
            public static void UpdateResetTotalLoginFail(int userId)    => Inst.ExeStoreNoneQuery("sp_Users_UpdateResetTotalLoginFail", userId);
            public List<Notification.UserCompany> GetIsAdminAndIsBoss() => ExeStoreToList<Notification.UserCompany>("sp_Users_GetIsAdminAndIsBoss");
        }

        public class DataSource : Query<User>, ICompanyValidate
        {
            [Where.InTreeCompany] new public int    CompanyId    { set; get; }
            [Where.Equal]             public string EmployeeCode { set; get; }

            protected override void OnBuilding()
            {
                Join<Company>().Get(f => f.Name, e => e.CompanyName).Gets(c => c.Phone, c => c.SubDomain);
                Join<User>(f => f.CreatedBy).Get(f => f.UserName, e => e.CreatedByName);
            }
        }
    }
}