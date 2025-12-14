using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
namespace Core.Business.Entities
{
    [TableInfo(TableName = "[User.Roles]", Name = "Quyền")]
    public class Role : MainDb.Entity<Role>, IModel<int>, IEntityForLogShowName
    {
        #region properties
        [FieldIdentity] public int RoleId { set; get; }
        [Field(Name = "Vai trò")] public string Name { set; get; }
        #endregion

        public int Key
        {
            get => RoleId;
            set => RoleId = value;
        }
    }
}