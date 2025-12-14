using Core.DataBase.ADOProvider.Attributes;
using System.Collections.Generic;
using Core.Extensions;
using Core.Attributes;
namespace Core.Business.Entities
{
    [TableInfo(TableName = "UserPermissions", Name="Quyền nhân viên")]
    public class UserPermission : MainDb.Entity<UserPermission>
    {
        #region properties
        [Field] public int UserId { set; get; }
        [Field] public int PermissionId { set; get; }
        [Field] public string PermissionIds { set; get; }
        #endregion
        
        public List<int> GetPermissionOfUser2(int userId) 
        {
            var up = SelectFirst(u => u.UserId == userId);
            if (up == null) return new List<int> { };

            return ConvertToListPermission(up.PermissionIds);     
        }

        public static void DoSave(int userId, List<int> permissions) => Inst.ExeStoreNoneQuery("sp_UserPermissions_Save", userId, EncryptPermission(permissions));

        public static string EncryptPermission(List<int> permissions)
        {
            var store = new Store { Permissions = permissions };
            var pers = store.SerializeToString().Encryt();
            return pers;
        }
        public class Store
        {
            [PropertyIndex(Index = 0)] public List<int> Permissions { set; get; }
        }
        public static List<int> ConvertToListPermission(string permissions)
        {
            if (permissions.IsNull()) return new List<int> { };

            var p = permissions.Decrypt().Deserialize<Store>();
            return p.Permissions ?? new List<int> { };
        }
    }
}
