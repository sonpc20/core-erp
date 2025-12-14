using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using System.Collections.Generic;
namespace Core.Business.Entities
{
    [TableInfo(TableName = MainDbTable.PackageServiceModules)]
    public class PackageServiceModule : MainDb.Entity<PackageServiceModule>
    {
        [FieldIdentity] public int    Id               { set; get; }
        [Field]         public int    PackageServiceId { set; get; }
        [Field]         public int    PermissionId     { set; get; }
        [Field]         public string PermissionIds    { set; get; }

        public class Query : Query<PackageServiceModule>
        {
            [Where.Equal] public int PackageServiceId { set; get; }
        }

        public static List<int> GetPermissions(int packageServiceId)
        {
            var psm = new Query { PackageServiceId = packageServiceId }.GetFirst();
            return psm == null ? new List<int> { } : UserPermission.ConvertToListPermission(psm.PermissionIds);
        }
        public static void Save(int packageServiceId, List<int> permissions)
        {
            var psm = new Query { PackageServiceId = packageServiceId }.GetFirst() ?? new PackageServiceModule { PackageServiceId = packageServiceId };
            psm.PermissionIds = UserPermission.EncryptPermission(permissions);
            psm.Upsert();
        }                
        public static List<PackageServiceModule> GetByCompanyId(int companyId) => Inst.ExeStoreToList("sp_PackageServiceModules_GetByCompanyId", companyId);
    }
}