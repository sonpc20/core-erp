using Core.DataBase.ADOProvider.Attributes;
using System;

namespace Core.Business.Entities
{
    [TableInfo(TableName = "[Core.Indentities]")]
    public class Identity : MainDb.Entity<Identity>
    {
        #region Properties
        [FieldIdentity] public int IdentityId { set; get; }
        [Field] public int CompanyId { set; get; }
        [Field] public ObjectType EntityType { set; get; }
        [Field] public int CurrentValue { set; get; }
        [Field] public string EntityValue { set; get; }
        #endregion

        public class Db : MainDb.Entity<Db>
        {
            // public static Identity Get(int companyId, ObjectType module, DateTime date) => Inst.ExeStoreToFirst<Identity>("sp_Core_Indentities_Get", companyId, module, date.Date);
            public Identity Get(int companyId, ObjectType module, DateTime date, string entityValue) => ExeStoreToFirst<Identity>("sp_Core_Indentities_Get_2", companyId, module, date.Date, entityValue);
            public void UpdateIncermentValue(int companyId, ObjectType module, DateTime date, string entityValue) => ExeStoreNoneQuery("sp_Core_Indentities_UpdateIncermentValue_2", companyId, module, date.Date, entityValue);
        }
        public static readonly DateTime Date = new DateTime(2023, 10, 10);
    }
}