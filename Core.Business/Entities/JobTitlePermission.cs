using Core.Business.Services;
using Core.DataBase.ADOProvider.Attributes;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    [TableInfo(TableName = "[Core.JobTitles.Permissions]", Name = "Quyền của chức danh")]
    public class JobTitlePermission : MainDb.Entity<JobTitlePermission>
    {
        #region Properties
        [FieldIdentity] public int    JobTitlePermissionId { set; get; }
        [Field]         public int    JobTitleId           { get; set; }
        [Field]         public string PermissionIds        { get; set; }
        #endregion

        public class Query : Query<JobTitlePermission>
        {
            [Where.Equal] public int JobTitleId { set; get; }
        }

        public static void Save(int jobTitleId, List<int> permissions)
        {
            var jobTitlePermission = new Query { JobTitleId = jobTitleId }.GetFirst() ?? new JobTitlePermission { JobTitleId = jobTitleId };
            jobTitlePermission.PermissionIds = UserPermission.EncryptPermission(permissions);
            jobTitlePermission.Upsert();
        }
        public static List<int> Get(int jobTitleId)
        {
            var jobTitlePermission = new Query { JobTitleId = jobTitleId }.GetFirst();
            return jobTitlePermission == null ? new List<int> { } : UserPermission.ConvertToListPermission(jobTitlePermission.PermissionIds);
        }
    }
}