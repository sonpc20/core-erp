using Core.Extensions;

namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    class ShGetAllCommand : ShSelectCommand
    {
        public override void Build(ModelBase t, TSqlBuilder builder, params string[] fields) => BuildSelectAllField(builder);
        public override bool IsValid(TSqlBuilder builder) => !builder.TableInfo.IsNull();
    }
}
