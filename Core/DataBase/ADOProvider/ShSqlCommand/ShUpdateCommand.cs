using Core.Extensions;
using System.Linq;
namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    class ShUpdateCommand : ShCommand
    {
        public override void Build(ModelBase t, TSqlBuilder builder, params string[] fields)
        {   
            BuildWhere(t, builder);
            var f1 = string.Empty;

            builder.AllProperties.SJoin(builder.Fields, p => p.Name, fnt => fnt.FieldName, (p, fnt) => 
            {
                if ((!fnt.IsKey) && ((fields.Length == 0 && ByFieldCondition(t, fnt)) || fields.Contains(p.Name))) // Nếu không phải key thì mới build câu lệnh
                {
                    f1 += "t.[{0}]= @{0},".Frmat(p.Name);
                    Parameter[p.Name] = t.Eval(p.Name);
                }
            });

            f1 = f1.TrimEnd(',');

            // Thực hiện build command
            Command = "UPDATE t SET {0} FROM {1} t ".Frmat(f1, builder.TableInfo.TableName) + Command;
        }
    }
}