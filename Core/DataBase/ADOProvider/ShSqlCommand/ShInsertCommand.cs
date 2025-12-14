using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using System.Linq;
namespace Core.DataBase.ADOProvider.ShSqlCommand
{
    class ShInsertCommand : ShCommand
    {
        public override void Build(ModelBase t, TSqlBuilder builder, params string[] fields)
        {
            var f1 = string.Empty; // Các field cần insert
            var f2 = string.Empty; // Tham số của các field cần insert

            builder.AllProperties.SJoin(builder.Fields, p => p.Name, fn => fn.FieldName, (p, fn) =>
            {
                if (fn.KeyType != KeyType.Identity && ByFieldCondition(t, fn)) // Nếu không phải là tự tăng mới build câu lệnh
                {
                    f1 += "[" + p.Name + "],";
                    f2 += "@" + p.Name + ",";
                    Parameter[p.Name] = t.Eval(p.Name);
                }
            });

            // Xem có trường tự tăng thì lấy ra số tự tăng
            var fnk = builder.FieldPKs.FirstOrDefault(f => f != null && f.KeyType == KeyType.Identity);

            // Tạo identity theo key tự tăng
            var @identity = fnk != null ? "SELECT SCOPE_IDENTITY() {0}".Frmat(fnk.FieldName) : "SELECT 0";

            f1 = f1.TrimEnd(',');
            f2 = f2.TrimEnd(',');

            // Build câu lệnh
            Command = "BEGIN INSERT INTO {0} ({1}) VALUES ({2}) {3} END".Frmat(builder.TableInfo.TableName, f1, f2, @identity);
        }        
    }

    class ShInsertPassConditionFieldDenyCommand : ShInsertCommand
    {
        protected override bool ByFieldCondition(ModelBase t, FieldAttribute fa) => true;
    }
}