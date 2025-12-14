using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    public abstract class ShCommand
    {
        public string Command { get; set; } = string.Empty;
        public Param Parameter { get; set; } = new Param();
        public abstract void Build(ModelBase t, TSqlBuilder builder, params string[] fields);
        protected void BuildWhere(ModelBase t, TSqlBuilder builder)
        {
            Command += " WHERE";
            builder.FieldPKs.ForEach(f =>
            {
                Command += " t.[{0}] = @{0}".Frmat(f.FieldName) + " AND";
                Parameter[f.FieldName] = t.Eval(f.FieldName);
            });
            Command = Command.Substring(0, Command.LastIndexOf("AND"));
        }
        public virtual bool IsValid(TSqlBuilder builder) => !builder.TableInfo.IsNull() && !builder.FieldPKs.IsNull() && builder.FieldPKs.Count != 0;

        protected virtual bool ByFieldCondition(ModelBase t, FieldAttribute fa)
        {
            if (!(fa is IFieldUpdateByCondition)) return true;
            return (fa as IFieldUpdateByCondition).Condition(t);
        }
    }

    abstract class ShSelectCommand : ShCommand
    {
        protected void BuildSelectAllField(TSqlBuilder builder)
        {
            Command += " SELECT";
            builder.AllProperties.ForEach(p => Command += " t.[{0}],".Frmat(p.Name));
            Command = Command.TrimEnd(',') + " FROM {0} t".Frmat(builder.TableInfo.TableName);
        }
    }
}