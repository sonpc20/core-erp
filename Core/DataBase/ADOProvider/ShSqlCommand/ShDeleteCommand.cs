using Core.Extensions;

namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    class ShDeleteCommand : ShCommand
    {
        public override void Build(ModelBase t, TSqlBuilder builder, params string[] fields)
        {
            BuildWhere(t, builder);
            Command = "DELETE t FROM {0} t ".Frmat(builder.TableInfo.TableName) + Command;
        }
    }
}
