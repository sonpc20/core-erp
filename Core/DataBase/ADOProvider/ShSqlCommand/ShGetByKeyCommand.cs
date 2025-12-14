namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    class ShGetByKeyCommand : ShSelectCommand
    {
        public override void Build(ModelBase t, TSqlBuilder builder, params string[] fields)
        {
            BuildSelectAllField(builder);
            BuildWhere(t, builder);
        }
    }
}